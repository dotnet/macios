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

fetch_backport_prs ()
{
	local cutoff
	local cursor=""
	local page_file="$temporary_directory/page.json"
	local branch label source_file source_number query_string target_branch
	local branches_file seen_branches_file next_branches_file searched_sources_file
	local parents_file="$temporary_directory/stack-parents.jsonl"

	cutoff=$(jq -rs '[.[][].createdAt] | min // ""' "$temporary_directory"/sources-*.json)
	: > "$temporary_directory/backports.jsonl"

	while [[ -n $cutoff ]]; do
		# shellcheck disable=SC2016 # GraphQL variables are not shell variables.
		gh api graphql \
			-F owner="${repository%/*}" \
			-F name="${repository#*/}" \
			${cursor:+-f endCursor="$cursor"} \
			-f query='
				query($owner: String!, $name: String!, $endCursor: String) {
					repository(owner: $owner, name: $name) {
						defaultBranchRef { name }
						pullRequests(first: 100, after: $endCursor, orderBy: {field: CREATED_AT, direction: DESC}) {
							nodes { number title url state body createdAt baseRefName headRefName headRepository { nameWithOwner } }
							pageInfo { hasNextPage endCursor }
						}
					}
				}
			' > "$page_file"

		default_branch=$(jq -r '.data.repository.defaultBranchRef.name' "$page_file")

		jq -c --arg net10 "$net10_branch" --arg net11 "$net11_branch" --arg cutoff "$cutoff" '
			.data.repository as $repo |
			$repo.pullRequests.nodes[] |
			select(.createdAt >= $cutoff) |
			select(.baseRefName != $repo.defaultBranchRef.name or .baseRefName == $net10 or .baseRefName == $net11)
		' "$page_file" >> "$temporary_directory/backports.jsonl"

		if ! jq -e --arg cutoff "$cutoff" '
			.data.repository.pullRequests |
			.pageInfo.hasNextPage and (.nodes[-1].createdAt >= $cutoff)
		' "$page_file" > /dev/null; then
			break
		fi
		cursor=$(jq -r '.data.repository.pullRequests.pageInfo.endCursor' "$page_file")
	done

	# Search for old backports per target when no recent direct backport exists.
	searched_sources_file="$temporary_directory/searched-sources.txt"
	: > "$searched_sources_file"
	for label in backport-to-net10.0 backport-to-net11.0; do
		source_file="$temporary_directory/sources-$label.json"
		if [[ $label == "backport-to-net10.0" ]]; then
			target_branch=$net10_branch
		else
			target_branch=$net11_branch
		fi

		while IFS= read -r source_number; do
			if jq -es --arg source "$source_number" --arg target "$target_branch" '
				any(.[]; .baseRefName == $target and any((.body // "") | scan("(?i)backport of (?:https://github\\.com/[^/\\s]+/[^/\\s]+/pull/)?#?([0-9]+)"); .[0] == $source))
			' "$temporary_directory/backports.jsonl" > /dev/null; then
				continue
			fi
			if grep -Fqx -- "$source_number" "$searched_sources_file"; then
				continue
			fi
			printf '%s\n' "$source_number" >> "$searched_sources_file"

			query_string="repo:$repository is:pr in:body \"Backport of #$source_number\""
			# shellcheck disable=SC2016 # GraphQL variables are not shell variables.
			gh api graphql \
				--paginate \
				--slurp \
				-f queryString="$query_string" \
				-f query='
					query($queryString: String!, $endCursor: String) {
						search(query: $queryString, type: ISSUE, first: 100, after: $endCursor) {
							nodes {
								... on PullRequest {
									number title url state body createdAt baseRefName headRefName headRepository { nameWithOwner }
								}
							}
							pageInfo { hasNextPage endCursor }
						}
					}
				' |
				jq -c --arg source "$source_number" --arg cutoff "$cutoff" '
					[.[].data.search.nodes[]? |
						select(.createdAt < $cutoff) |
						select(([((.body // "") | scan("(?i)backport of (?:https://github\\.com/[^/\\s]+/[^/\\s]+/pull/)?#?([0-9]+)") | .[0])] | index($source)) != null)
					][]
				' >> "$temporary_directory/backports.jsonl"
		done < <(jq -r '.[].number | tostring' "$source_file")
	done

	branches_file="$temporary_directory/stack-branches.txt"
	seen_branches_file="$temporary_directory/seen-stack-branches.txt"
	next_branches_file="$temporary_directory/next-stack-branches.txt"
	: > "$seen_branches_file"

	jq -rs \
		--arg default "$default_branch" \
		--arg net10 "$net10_branch" \
		--arg net11 "$net11_branch" \
		'[.[] |
			select((.body // "") | test("(?i)backport of (?:https://github\\.com/[^/\\s]+/[^/\\s]+/pull/)?#?[0-9]+")) |
			.baseRefName |
			select(. != $default and . != $net10 and . != $net11)
		] | unique[]' \
		"$temporary_directory/backports.jsonl" > "$branches_file"

	# Resolve older stack parents by their head branch instead of paging through
	# every pull request created before the oldest labeled source pull request.
	while [[ -s $branches_file ]]; do
		IFS= read -r branch < "$branches_file"
		tail -n +2 "$branches_file" > "$next_branches_file"
		mv "$next_branches_file" "$branches_file"

		if grep -Fqx -- "$branch" "$seen_branches_file"; then
			continue
		fi
		printf '%s\n' "$branch" >> "$seen_branches_file"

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
							nodes { number title url state body createdAt baseRefName headRefName headRepository { nameWithOwner } }
							pageInfo { hasNextPage endCursor }
						}
					}
				}
			' |
			jq -c --arg repository "$repository" '
				[.[].data.repository.pullRequests.nodes[] |
					select(.headRepository.nameWithOwner == $repository)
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
		unique_by(.number) |
		sort_by([if .state == "MERGED" then 2 elif .state == "OPEN" then 1 else 0 end, .createdAt]) |
		reverse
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
	local target_ref
	local sources_file="$temporary_directory/sources-$label.json"
	local history_file="$temporary_directory/history.json"
	local results_file="$temporary_directory/results.json"
	local message prefix source_title index remaining
	local message_width=0
	local merged_count=0
	local messages=() prefixes=() titles=()

	git fetch "$remote" "$target_branch" --quiet
	target_ref=FETCH_HEAD

	git log --format='%H%x1f%B%x1e' "$target_ref" |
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

	jq \
		--arg branch "$target_branch" \
		--arg repository "$repository" \
		--arg default "$default_branch" \
		--arg net10 "$net10_branch" \
		--arg net11 "$net11_branch" \
		--slurpfile backports "$temporary_directory/backports.json" \
		--slurpfile history "$history_file" \
		'
			def reaches_target($branch; $target; $default; $net10; $net11; $heads; $visited):
				if $branch == $target then true
				elif $branch == $default or $branch == $net10 or $branch == $net11 then false
				elif $visited[$branch] then false
				else
					($heads[$branch] // [] | unique) as $bases |
					if ($bases | length) != 1 then false
					else reaches_target($bases[0]; $target; $default; $net10; $net11; $heads; $visited + {($branch): true})
					end
				end;

			def index_backports($items; $field):
				reduce $items[] as $item (
					{};
					reduce (
						($item[$field] // "") |
						scan("(?i)backport of (?:https://github\\.com/[^/\\s]+/[^/\\s]+/pull/)?#?([0-9]+)") |
						.[0]
					) as $number (
						.;
						.[$number] //= $item
					)
				);

			(reduce $backports[0][] as $pr (
				{};
				if $pr.headRepository.nameWithOwner == $repository then
					.[$pr.headRefName] += [$pr.baseRefName]
				else . end
			)) as $heads |
			[$backports[0][] | select(reaches_target(.baseRefName; $branch; $default; $net10; $net11; $heads; {}))] as $target_backports |
			index_backports($target_backports; "body") as $backports_by_source |
			index_backports($history[0]; "message") as $commits_by_source |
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
							if $backport != null then "found"
							elif $commit != null then "found-in-history"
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
				(.backport.state // "-"),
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
