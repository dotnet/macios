#!/bin/bash

# Copyright (c) Microsoft Corporation.
# Licensed under the MIT License.

set -euo pipefail

repository=${REPOSITORY:-dotnet/macios}
remote=${REMOTE:-origin}
net10_branch=${NET10_BRANCH:-release/10.0.1xx}
net11_branch=${NET11_BRANCH:-release/11.0.1xx}
default_branch=""
verbose=0
script_directory=$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)

red=""
green=""
blue=""
yellow=""
cyan=""
reset=""
if [[ -t 1 && -z ${NO_COLOR:-} && ${TERM:-} != "dumb" ]]; then
	red=$'\033[31m'
	green=$'\033[32m'
	blue=$'\033[34m'
	yellow=$'\033[33m'
	cyan=$'\033[36m'
	reset=$'\033[0m'
fi

usage ()
{
	cat <<EOF
Usage: $(basename "$0") [-v|--verbose] [-h|--help]

Verify that every merged pull request with a backport label has a pull request
targeting the corresponding release branch (directly or through a stack), or a
matching backport commit in that branch's history. Open, closed, and merged
backport pull requests all count.

Also report labeled issues whose linked closing pull requests in the same
repository lack the same backport label. Extra labels on pull requests are allowed.

Options:
  -v, --verbose  List merged backports instead of showing a count
  -h, --help     Show this help

Environment variables:
  REPOSITORY    GitHub repository (default: $repository)
  REMOTE        Git remote to fetch release branches from (default: $remote)
  NET10_BRANCH  .NET 10 target branch (default: $net10_branch)
  NET11_BRANCH  .NET 11 target branch (default: $net11_branch)
  NO_COLOR      Disable colored output when set
EOF
}

while [[ $# -gt 0 ]]; do
	case "$1" in
	-v|--verbose)
		verbose=1
		;;
	-h|--help)
		usage
		exit 0
		;;
	*)
		usage >&2
		exit 2
		;;
	esac
	shift
done

for command in gh git jq; do
	if ! command -v "$command" > /dev/null; then
		echo "error: '$command' is required." >&2
		exit 2
	fi
done

repository=$(gh api "repos/$repository" --jq '.full_name')

temporary_directory=$(mktemp -d)
trap 'rm -rf "$temporary_directory"' EXIT

missing=0
label_mismatch=0

fetch_sources ()
{
	local label=$1

	# shellcheck disable=SC2016 # GraphQL variables are not shell variables.
	gh api graphql \
		--paginate \
		--slurp \
		-F owner="${repository%/*}" \
		-F name="${repository#*/}" \
		-f label="$label" \
		-f query='
			query($owner: String!, $name: String!, $label: String!, $endCursor: String) {
				repository(owner: $owner, name: $name) {
					pullRequests(first: 100, after: $endCursor, labels: [$label], states: MERGED, orderBy: {field: CREATED_AT, direction: DESC}) {
						nodes { number title url baseRefName createdAt }
						pageInfo { hasNextPage endCursor }
					}
				}
			}
		' |
		jq '[.[].data.repository.pullRequests.nodes[]]' > "$temporary_directory/sources-$label.json"
}

fetch_backport_search ()
{
	local query_string=$1
	local cursor=""
	local page_file="$temporary_directory/page.json"
	local search_count has_next_page

	while :; do
		# shellcheck disable=SC2016 # GraphQL variables are not shell variables.
		gh api graphql \
			-F queryString="$query_string" \
			${cursor:+-f endCursor="$cursor"} \
			-f query='
				query($queryString: String!, $endCursor: String) {
					search(query: $queryString, type: ISSUE, first: 100, after: $endCursor) {
						issueCount
						nodes {
							... on PullRequest {
								number title url state body createdAt mergedAt baseRefName headRefName headRepository { nameWithOwner } mergeCommit { oid }
							}
						}
						pageInfo { hasNextPage endCursor }
					}
				}
			' > "$page_file" || return 1

		search_count=$(jq -er '.data.search.issueCount' "$page_file") || return 1
		if [[ ! $search_count =~ ^[0-9]+$ ]]; then
			printf 'GitHub search returned an invalid result count: %s\n' "$search_count" >&2
			return 1
		fi
		if [[ $search_count -gt 1000 ]]; then
			return 2
		fi
		jq -c -L "$script_directory" \
			--arg repository "$repository" \
			--slurpfile source_numbers "$temporary_directory/source-numbers.json" \
			'
				include "check-backports";
				($source_numbers[0]) as $source_numbers |
				.data.search.nodes[]? as $pr |
				select($pr.number != null) |
				select(any(
					backport_sources($pr.body; $repository)[];
					. as $number | $source_numbers | index($number) != null
				)) |
				$pr
			' "$page_file" >> "$temporary_directory/backports.jsonl" || return 1
		has_next_page=$(jq -er '
			if .data.search.pageInfo.hasNextPage == true then "true"
			elif .data.search.pageInfo.hasNextPage == false then "false"
			else error("Missing or invalid hasNextPage value")
			end
		' "$page_file") || return 1
		case $has_next_page in
		true)
			cursor=$(jq -er '.data.search.pageInfo.endCursor' "$page_file") || return 1
			if [[ -z $cursor ]]; then
				printf 'GitHub search indicated another page but returned no cursor.\n' >&2
				return 1
			fi
			;;
		false)
			break
			;;
		*)
			printf 'GitHub search returned an invalid pagination flag: %s\n' "$has_next_page" >&2
			return 1
			;;
		esac
	done
}

fetch_backport_prs ()
{
	local branch label target_branch history_file query_string search_count year month month_end start_year current_year result
	local branches_file seen_parent_branches_file next_branches_file
	local parents_file="$temporary_directory/stack-parents.jsonl"

	if [[ $(jq -rs '[.[][]] | length' "$temporary_directory"/sources-*.json) -eq 0 ]]; then
		default_branch=$(gh api "repos/$repository" --jq '.default_branch')
		printf '[]\n' > "$temporary_directory/backports.json"
		for label in backport-to-net10.0 backport-to-net11.0; do
			printf '[]\n' > "$temporary_directory/history-$label.json"
		done
		return
	fi

	default_branch=$(gh api "repos/$repository" --jq '.default_branch')
	: > "$temporary_directory/backports.jsonl"
	jq -rs '[.[][] | .number | tostring] | unique' "$temporary_directory"/sources-*.json > "$temporary_directory/source-numbers.json"
	start_year=$(jq -rs '[.[][] | .createdAt] | min | split("-")[0] | tonumber' "$temporary_directory"/sources-*.json)

	current_year=$(date +%Y)
	for ((year = start_year; year <= current_year; year++)); do
		query_string="repo:$repository is:pr in:body (\"Backport of\" OR \"Source PR\") created:$year-01-01..$year-12-31"
		if fetch_backport_search "$query_string"; then
			continue
		else
			result=$?
		fi
		if [[ $result -ne 2 ]]; then
			return "$result"
		fi

		for ((month = 1; month <= 12; month++)); do
			printf -v search_count '%02d' "$month"
			case $month in
			1|3|5|7|8|10|12)
				month_end=31
				;;
			4|6|9|11)
				month_end=30
				;;
			2)
				if (( year % 400 == 0 || (year % 4 == 0 && year % 100 != 0) )); then
					month_end=29
				else
					month_end=28
				fi
				;;
			esac
			query_string="repo:$repository is:pr in:body (\"Backport of\" OR \"Source PR\") created:$year-$search_count-01..$year-$search_count-$month_end"
			if fetch_backport_search "$query_string"; then
				continue
			else
				result=$?
			fi
			if [[ $result -ne 2 ]]; then
				return "$result"
			fi
			printf 'GitHub search found more than 1,000 candidate PRs in %s-%s; the 1,000-result search limit prevents a complete scan.\n' "$year" "$search_count" >&2
			return 1
		done
	done

	# Save each target's history to recognize marker-bearing direct commits.
	for label in backport-to-net10.0 backport-to-net11.0; do
		if [[ $label == "backport-to-net10.0" ]]; then
			target_branch=$net10_branch
		else
			target_branch=$net11_branch
		fi
		history_file="$temporary_directory/history-$label.json"
		git fetch "$remote" "$target_branch" --quiet
		git log --format='%H%x1f%B%x1e' FETCH_HEAD |
			jq -Rs '
				split("\u001e") |
				map(
					ltrimstr("\n") |
					select(length > 0) |
					split("\u001f") |
					{
						commit: .[0],
						message: (.[1:] | join("\u001f"))
					}
				)
			' > "$history_file"
	done

	branches_file="$temporary_directory/stack-branches.txt"
	seen_parent_branches_file="$temporary_directory/seen-parent-branches.txt"
	next_branches_file="$temporary_directory/next-stack-branches.txt"
	: > "$seen_parent_branches_file"

	jq -L "$script_directory" -sr \
		--arg default "$default_branch" \
		--arg net10 "$net10_branch" \
		--arg net11 "$net11_branch" \
		--arg repository "$repository" \
		'
			include "check-backports";
			[.[] |
				select((backport_sources(.body; $repository) | length) > 0) |
				.baseRefName |
				select(. != $default and . != $net10 and . != $net11)
			] | unique[]
		' \
		"$temporary_directory/backports.jsonl" > "$branches_file"

	# Follow the parent chain of marker-bearing backports; unrelated release PRs need no lookup.
	while [[ -s $branches_file ]]; do
		IFS= read -r branch < "$branches_file"
		tail -n +2 "$branches_file" > "$next_branches_file"
		mv "$next_branches_file" "$branches_file"

		if grep -Fqx -- "$branch" "$seen_parent_branches_file"; then
			continue
		fi
		printf '%s\n' "$branch" >> "$seen_parent_branches_file"

		# shellcheck disable=SC2016 # GraphQL variables are not shell variables.
		gh api graphql \
			--paginate \
			--slurp \
			-F owner="${repository%/*}" \
			-F name="${repository#*/}" \
			-f headRefName="$branch" \
			-f query='
				query($owner: String!, $name: String!, $headRefName: String!, $endCursor: String) {
					repository(owner: $owner, name: $name) {
						pullRequests(first: 100, after: $endCursor, headRefName: $headRefName, states: [OPEN, CLOSED, MERGED]) {
							nodes { number title url state createdAt mergedAt baseRefName headRefName headRepository { nameWithOwner } mergeCommit { oid } }
							pageInfo { hasNextPage endCursor }
						}
					}
				}
			' |
			jq -c --arg repository "$repository" '
				[.[].data.repository.pullRequests.nodes[]? |
					select((.headRepository.nameWithOwner // "" | ascii_downcase) == ($repository | ascii_downcase))
				][]
			' > "$parents_file"

		jq -r \
			--arg default "$default_branch" \
			--arg net10 "$net10_branch" \
			--arg net11 "$net11_branch" \
			'select(.baseRefName != $default and .baseRefName != $net10 and .baseRefName != $net11) | .baseRefName' \
			"$parents_file" >> "$branches_file"
		cat "$parents_file" >> "$temporary_directory/backports.jsonl"
	done

	jq -s '
		reduce .[] as $pr (
			{};
			(.[$pr.number | tostring] // {}) as $existing |
			.[$pr.number | tostring] = ($existing + $pr)
		) |
		[.[]]
	' "$temporary_directory/backports.jsonl" > "$temporary_directory/backports.json"
}

check_issue_labels ()
{
	local label=$1
	local issues_file="$temporary_directory/issues.json"
	local pull_requests_file="$temporary_directory/issue-pull-requests.json"
	local labels_file="$temporary_directory/labels.json"
	local issue_number issue_url more_pull_requests pr_number pr_url pr_repository truncated
	local found_mismatch=0

	# shellcheck disable=SC2016 # GraphQL variables are not shell variables.
	gh api graphql \
		--paginate \
		--slurp \
		-F owner="${repository%/*}" \
		-F name="${repository#*/}" \
		-f label="$label" \
		-f query='
			query($owner: String!, $name: String!, $label: String!, $endCursor: String) {
				repository(owner: $owner, name: $name) {
					issues(first: 100, after: $endCursor, labels: [$label], states: [OPEN, CLOSED]) {
						nodes {
							number url
							closedByPullRequestsReferences(first: 25, includeClosedPrs: true) {
								nodes {
									number url state
									repository { nameWithOwner }
									labels(first: 100) {
										nodes { name }
										labelsPageInfo: pageInfo { hasNextPage }
									}
								}
								referencesPageInfo: pageInfo { hasNextPage }
							}
						}
						pageInfo { hasNextPage endCursor }
					}
				}
			}
		' |
		jq '[.[].data.repository.issues.nodes[]]' > "$issues_file"

	while IFS=$'\t' read -r issue_number issue_url more_pull_requests; do
		if [[ $more_pull_requests == "true" ]]; then
			# shellcheck disable=SC2016 # GraphQL variables are not shell variables.
			gh api graphql \
				--paginate \
				--slurp \
				-F owner="${repository%/*}" \
				-F name="${repository#*/}" \
				-F number="$issue_number" \
				-f query='
					query($owner: String!, $name: String!, $number: Int!, $endCursor: String) {
						repository(owner: $owner, name: $name) {
							issue(number: $number) {
								closedByPullRequestsReferences(first: 100, after: $endCursor, includeClosedPrs: true) {
									nodes {
										number url state
										repository { nameWithOwner }
										labels(first: 100) {
											nodes { name }
											labelsPageInfo: pageInfo { hasNextPage }
										}
									}
									pageInfo { hasNextPage endCursor }
								}
							}
						}
					}
				' |
				jq '[.[].data.repository.issue.closedByPullRequestsReferences.nodes[]]' > "$pull_requests_file"
		else
			jq --argjson number "$issue_number" '
				.[] | select(.number == $number) | .closedByPullRequestsReferences.nodes
			' "$issues_file" > "$pull_requests_file"
		fi

		while IFS=$'\t' read -r pr_number pr_url pr_repository truncated; do
			if [[ $truncated == "true" ]]; then
				gh api --paginate --slurp "repos/$pr_repository/issues/$pr_number/labels" |
					jq '[.[][] | .name]' > "$labels_file"
			else
				jq --argjson number "$pr_number" --arg repository "$pr_repository" '
					.[] | select(.number == $number and .repository.nameWithOwner == $repository and .state != "CLOSED") |
					[.labels.nodes[].name]
				' "$pull_requests_file" > "$labels_file"
			fi
			if ! jq -e --arg label "$label" 'index($label) != null' "$labels_file" > /dev/null; then
				if [[ $found_mismatch -eq 0 ]]; then
					printf '%s%s: issue labels%s\n' "$cyan" "$label" "$reset"
					found_mismatch=1
				fi
				printf '  %s[LABEL MISMATCH]%s Issue %s -> PR %s lacks %s\n' "$red" "$reset" "$issue_url" "$pr_url" "$label"
				label_mismatch=1
			fi
		done < <(
			jq -r --arg repository "$repository" '
				.[] | select(.repository.nameWithOwner == $repository and .state != "CLOSED") |
				[.number, .url, .repository.nameWithOwner, .labels.labelsPageInfo.hasNextPage] | @tsv
			' "$pull_requests_file"
		)
	done < <(jq -r '.[] | [.number, .url, .closedByPullRequestsReferences.referencesPageInfo.hasNextPage] | @tsv' "$issues_file")
	if [[ $found_mismatch -ne 0 ]]; then
		echo
	fi
}

check_backports ()
{
	local label=$1
	local target_branch=$2
	local sources_file="$temporary_directory/sources-$label.json"
	local history_file="$temporary_directory/history-$label.json"
	local results_file="$temporary_directory/results.json"
	local message prefix source_title index remaining
	local message_width=0
	local merged_count=0
	local messages=() prefixes=() titles=()

	jq -L "$script_directory" \
		--arg branch "$target_branch" \
		--arg repository "$repository" \
		--arg default "$default_branch" \
		--arg net10 "$net10_branch" \
		--arg net11 "$net11_branch" \
		--slurpfile backports "$temporary_directory/backports.json" \
		--slurpfile history "$history_file" \
		'
			include "check-backports";

			def active_parents($parents):
				([$parents[] | select(.state == "OPEN" or .state == "MERGED")]) as $active |
				if ($active | length) > 0 then $active else $parents end;

			def reaches_target($branch; $target; $default; $net10; $net11; $heads; $visited):
				if $branch == $target then true
				elif $branch == $default or $branch == $net10 or $branch == $net11 then false
				elif $visited[$branch] then false
				else
					active_parents($heads[$branch] // []) as $parents |
					([$parents[].baseRefName] | unique) as $bases |
					if ($bases | length) != 1 then false
					else reaches_target($bases[0]; $target; $default; $net10; $net11; $heads; $visited + {($branch): true})
					end
				end;

			def chain_is_merged($branch; $target; $default; $net10; $net11; $heads; $visited; $after_oid; $after_time; $history_oids):
				if $after_oid == null then false
				elif $branch == $target then $history_oids[$after_oid] == true
				elif $branch == $default or $branch == $net10 or $branch == $net11 then false
				elif $visited[$branch] then false
				else
					active_parents($heads[$branch] // []) as $parents |
					([$parents[].baseRefName] | unique) as $bases |
					if ($bases | length) != 1 or ($parents | length) != 1 or
						(all($parents[]; .baseRefName == $bases[0] and .state == "MERGED") | not) then false
					else
						$parents[0] as $parent |
						($parent.mergeCommit.oid // null) as $parent_oid |
						if $parent_oid == null then false
						elif $history_oids[$after_oid] != true and
							($after_time == null or $parent.mergedAt == null or $parent.mergedAt < $after_time) then false
						else chain_is_merged($bases[0]; $target; $default; $net10; $net11; $heads; $visited + {($branch): true}; $parent_oid; $parent.mergedAt; $history_oids)
						end
					end
				end;

			def index_backports($items; $field; $repository):
				reduce $items[] as $item (
					{};
					reduce backport_sources($item[$field]; $repository)[] as $number (
						.;
						.[$number] //= $item
					)
				);

			(reduce $backports[0][] as $pr (
				{};
				if $pr.headRefName != null and
					($pr.headRepository.nameWithOwner // "" | ascii_downcase) == ($repository | ascii_downcase) then
					.[$pr.headRefName] += [{
						baseRefName: $pr.baseRefName,
						state: $pr.state,
						mergedAt: $pr.mergedAt,
						mergeCommit: $pr.mergeCommit
					}]
				else . end
			)) as $heads |
			(reduce $history[0][] as $commit ({}; .[$commit.commit] = true)) as $history_oids |
			(
			[
				$backports[0][] |
				select(reaches_target(.baseRefName; $branch; $default; $net10; $net11; $heads; {})) |
				. + {
					effectiveState: (
						if .state != "MERGED" then .state
						elif chain_is_merged(.baseRefName; $branch; $default; $net10; $net11; $heads; {}; .mergeCommit.oid; .mergedAt; $history_oids) then "MERGED"
						else "STACKED"
						end
					)
				}
			] |
			sort_by([if .effectiveState == "MERGED" then 3 elif .effectiveState == "OPEN" then 2 elif .effectiveState == "STACKED" then 1 else 0 end, .createdAt]) |
			reverse
			) as $target_backports |
			index_backports($target_backports; "body"; $repository) as $backports_by_source |
			index_backports($history[0]; "message"; $repository) as $commits_by_source |
			map(
				. as $source
				| if .baseRefName == $branch then
					. + { backport: ., result: "already-targets-branch" }
				else
					($backports_by_source[$source.number | tostring]) as $backport
					| ($commits_by_source[$source.number | tostring]) as $commit
					| . + {
						backport: $backport,
						commit: $commit,
						result: (
							if $backport.effectiveState == "MERGED" then "found"
							elif $commit != null then "found-in-history"
							elif $backport != null then "found"
							else "missing"
							end
						)
					}
				end
			)
		' "$sources_file" > "$results_file"

	printf '%s%s -> %s%s\n' "$cyan" "$label" "$target_branch" "$reset"
	if [[ $(jq length "$results_file") -eq 0 ]]; then
		printf '  %sNo merged pull requests have this label.%s\n' "$yellow" "$reset"
		if [[ $verbose -eq 0 ]]; then
			printf '  %s[OK]%s Merged backports found: 0\n' "$green" "$reset"
		fi
		echo
		return
	fi

	while IFS=$'\t' read -r result source_number backport_number backport_state history_commit source_title; do
		prefix="${green}[OK]$reset      "
		case "$result" in
		already-targets-branch)
			printf -v message '#%s already targets %s' "$source_number" "$target_branch"
			;;
		found)
			if [[ $backport_state == "MERGED" && $verbose -eq 0 ]]; then
				merged_count=$((merged_count + 1))
				continue
			fi
			printf -v message '#%s -> #%s (%s)' "$source_number" "$backport_number" "$backport_state"
			;;
		found-in-history)
			if [[ $verbose -eq 0 ]]; then
				merged_count=$((merged_count + 1))
				continue
			fi
			printf -v message '#%s -> commit %.12s (in %s history)' "$source_number" "$history_commit" "$target_branch"
			;;
		missing)
			prefix="${red}[MISSING]$reset "
			printf -v message '#%s has no backport PR or commit' "$source_number"
			missing=1
			;;
		esac
		prefixes+=("$prefix")
		messages+=("$message")
		titles+=("$source_title")
		if [[ ${#message} -gt $message_width ]]; then
			message_width=${#message}
		fi
	done < <(
		jq -r '
			.[] | [
				.result,
				.number,
				(.backport.number // "-"),
				(.backport.effectiveState // "-"),
				(.commit.commit // "-"),
				.title
			] | @tsv
		' "$results_file"
	)
	for index in "${!messages[@]}"; do
		message=${messages[$index]}
		printf '  %s' "${prefixes[$index]}"
		remaining=$message
		while [[ $remaining =~ ^([^#]*)#([0-9]+)(.*)$ ]]; do
			printf '%s' "${BASH_REMATCH[1]}"
			if [[ -t 1 && ${TERM:-} != "dumb" ]]; then
				printf '\033]8;;https://github.com/%s/pull/%s\a#%s\033]8;;\a' "$repository" "${BASH_REMATCH[2]}" "${BASH_REMATCH[2]}"
			else
				printf '#%s' "${BASH_REMATCH[2]}"
			fi
			remaining=${BASH_REMATCH[3]}
		done
		remaining=${remaining//"(MERGED)"/"(${green}MERGED${reset})"}
		remaining=${remaining//"(OPEN)"/"(${blue}OPEN${reset})"}
		printf '%s%*s  %s\n' "$remaining" "$((message_width - ${#message}))" "" "${titles[$index]}"
	done
	if [[ $verbose -eq 0 ]]; then
		printf '  %s[OK]%s Merged backports: %s\n' "$green" "$reset" "$merged_count"
	fi
	echo
}

check_issue_labels "backport-to-net11.0"
check_issue_labels "backport-to-net10.0"
fetch_sources "backport-to-net11.0"
fetch_sources "backport-to-net10.0"
fetch_backport_prs
check_backports "backport-to-net11.0" "$net11_branch"
check_backports "backport-to-net10.0" "$net10_branch"

if [[ $missing -ne 0 ]]; then
	printf '%sOne or more backports are missing.%s\n' "$red" "$reset" >&2
fi

if [[ $label_mismatch -ne 0 ]]; then
	printf '%sOne or more issue backport labels are missing from linked pull requests.%s\n' "$red" "$reset" >&2
	exit 1
fi

if [[ $missing -ne 0 ]]; then
	exit 1
fi

printf '%sAll labeled pull requests have a backport, and issue labels match.%s\n' "$green" "$reset"
