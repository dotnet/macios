# Copyright (c) Microsoft Corporation.
# Licensed under the MIT License.

def repo_matches($owner; $name; $repository):
	(($owner + "/" + $name) | ascii_downcase) == ($repository | ascii_downcase);

# Removes complete HTML comments from a line. An unterminated "<!--" only
# starts a comment if a later line closes it.
def strip_line_comments($closed_later):
	gsub("<!--[\\s\\S]*?-->"; "") as $text |
	if ($text | contains("<!--")) and $closed_later then
		{text: ($text | sub("<!--[\\s\\S]*$"; "")), open: true}
	else
		{text: $text, open: false}
	end;

def strip_ignored_content($text):
	($text // "" | gsub("\\r\\n?"; "\n") | split("\n")) as $lines |
	([$lines | to_entries[] | select(.value | contains("-->")) | .key] | max // -1) as $last_close |
	reduce range(0; $lines | length) as $i (
		{fence: "", comment: false, lines: []};
		$lines[$i] as $line |
		($i < $last_close) as $closed_later |
		if .comment then
			if ($line | contains("-->")) then
				($line | sub("^[\\s\\S]*?-->"; "") | strip_line_comments($closed_later)) as $rest |
				.comment = $rest.open |
				.lines += [$rest.text]
			else .
			end
		elif .fence != "" then
			.fence as $fence |
			if ($line | test("^[ \\t]*" + $fence[0:1] + "{" + ($fence | length | tostring) + ",}[ \\t]*$")) then
				.fence = ""
			else .
			end
		else
			($line | strip_line_comments($closed_later)) as $stripped |
			if $stripped.open then
				.comment = true |
				.lines += [$stripped.text]
			elif ($stripped.text | test("^[ \\t]*(`{3,}[^`]*|~{3,}.*)$")) then
				.fence = ($stripped.text | capture("^[ \\t]*(?<fence>`{3,}|~{3,})").fence)
			else
				.lines += [$stripped.text]
			end
		end
	) |
	.lines | join("\n");

def backport_sources($text; $repository):
	strip_ignored_content($text) as $cleaned |
	(
		[$cleaned | scan("(?im)^[ \\t]*Backport of #([0-9]+)(?:[ \\t]*[.,:;]?[ \\t]+[^\\n]+|[.]?)[ \\t]*$") | .[0]] +
		[
			$cleaned |
			scan("(?im)^[ \\t]*Backport of https://github\\.com/([^/\\s]+)/([^/\\s]+)/pull/([0-9]+)(?:[ \\t]*[.,:;]?[ \\t]+[^\\n]+|[.]?)[ \\t]*$") |
			select(repo_matches(.[0]; .[1]; $repository)) |
			.[2]
		] +
		[
			$cleaned |
			scan("(?im)^[ \\t]*(?:[-*][ \\t]*)?Source PR: https://github\\.com/([^/\\s]+)/([^/\\s]+)/pull/([0-9]+)(?:[ \\t]*[.,:;]?[ \\t]+[^\\n]+|[.]?)[ \\t]*$") |
			select(repo_matches(.[0]; .[1]; $repository)) |
			.[2]
		] +
		[$cleaned | scan("(?im)^[ \\t]*Single-commit backport of #([0-9]+) to [^\\n]+$") | .[0]]
	);
