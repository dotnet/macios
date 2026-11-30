# Copyright (c) Microsoft Corporation.
# Licensed under the MIT License.

def repo_matches($owner; $name; $repository):
	(($owner + "/" + $name) | ascii_downcase) == ($repository | ascii_downcase);

def strip_ignored_content($text):
	($text // "" | gsub("\\r\\n?"; "\n") | split("\n")) as $lines |
	reduce $lines[] as $line (
		{fence: "", lines: []};
		if .fence != "" then
			.fence as $fence |
			if ($line | test("^[ \\t]*" + $fence[0:1] + "{" + ($fence | length | tostring) + ",}[ \\t]*$")) then
				.fence = ""
			else .
			end
		elif ($line | test("^[ \\t]*(`{3,}[^`]*|~{3,}.*)$")) then
			.fence = ($line | capture("^[ \\t]*(?<fence>`{3,}|~{3,})").fence)
		else
			.lines += [$line]
		end
	) |
	.lines | join("\n") | gsub("<!--[\\s\\S]*?-->"; "");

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
