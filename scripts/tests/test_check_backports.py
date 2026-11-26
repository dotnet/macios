#!/usr/bin/env python3

# Copyright (c) Microsoft Corporation.
# Licensed under the MIT License.

import json
import os
from pathlib import Path
import subprocess
import tempfile
import unittest


SCRIPT = Path(__file__).resolve().parents[1] / "check-backports.sh"
LABEL10 = "backport-to-net10.0"
LABEL11 = "backport-to-net11.0"

GH = """#!/usr/bin/env python3
import json
import os
from pathlib import Path
import sys

args = sys.argv[1:]
fixture = json.loads(Path(os.environ["BACKPORT_FIXTURE"]).read_text())
if fixture.get("api_error"):
    sys.exit("GitHub API unavailable")
assert "--paginate" in args and "--slurp" in args, args
if args[1] != "graphql":
    print(json.dumps(fixture["label_pages"]))
    sys.exit()
params = dict(arg.split("=", 1) for arg in args if "=" in arg)
query = params["query"]
if "closedByPullRequestsReferences" in query:
    assert "includeClosedPrs: true" in query
    pages = fixture.get("closing", {}).get(params["number"], [[]])
    key = "closedByPullRequestsReferences"
    results = [{"data": {"repository": {"issue": {key: {"nodes": page}}}}} for page in pages]
elif "issues(first:" in query:
    assert "states: [OPEN, CLOSED]" in query
    pages = fixture.get("issues", {}).get(params["label"], [[]])
    results = [{"data": {"repository": {"issues": {"nodes": page}}}} for page in pages]
else:
    nodes = fixture.get("sources", {}).get(params.get("label"), []) if "label" in params else []
    results = [{"data": {"repository": {"pullRequests": {"nodes": nodes}}}}]
print(json.dumps(results))
"""

GIT = """#!/bin/bash
case "$1" in
fetch) exit 0 ;;
log) exit 0 ;;
*) echo "Unexpected git command: $*" >&2; exit 2 ;;
esac
"""


def issue(number):
    return {"number": number, "url": f"https://github.com/dotnet/macios/issues/{number}"}


def pr(number, labels, truncated=False):
    return {
        "number": number,
        "url": f"https://github.com/dotnet/macios/pull/{number}",
        "repository": {"nameWithOwner": "dotnet/macios"},
        "labels": {
            "nodes": [{"name": label} for label in labels],
            "pageInfo": {"hasNextPage": truncated},
        },
    }


class CheckBackportsTests(unittest.TestCase):
    def run_checker(self, fixture, *args):
        with tempfile.TemporaryDirectory() as directory:
            root = Path(directory)
            for name, content in (("gh", GH), ("git", GIT)):
                executable = root / name
                executable.write_text(content)
                executable.chmod(0o755)
            fixture_path = root / "fixture.json"
            fixture_path.write_text(json.dumps(fixture))
            env = dict(os.environ, PATH=f"{root}:{os.environ['PATH']}",
                       BACKPORT_FIXTURE=str(fixture_path), NO_COLOR="1")
            return subprocess.run(
                ["bash", str(SCRIPT), *args], env=env,
                capture_output=True, text=True, check=False,
            )

    def test_issue_labels_are_required_on_every_closing_pr(self):
        for label in (LABEL10, LABEL11):
            with self.subTest(label=label):
                result = self.run_checker({
                    "issues": {label: [[issue(1)], [issue(2)]]},
                    "closing": {
                        "1": [[pr(10, [label])], [pr(11, [])]],
                        "2": [[pr(12, [])]],
                    },
                })
                self.assertEqual(result.returncode, 1, result.stderr)
                self.assertEqual(result.stdout.count("[LABEL MISMATCH]"), 2)
                self.assertIn(f"Issue {issue(1)['url']} -> PR {pr(11, [])['url']} lacks {label}", result.stdout)
                self.assertIn(f"Issue {issue(2)['url']} -> PR {pr(12, [])['url']} lacks {label}", result.stdout)
                self.assertIn("issue backport labels are missing", result.stderr)

    def test_extra_pr_labels_and_unlinked_issues_are_allowed(self):
        result = self.run_checker({
            "issues": {LABEL10: [[issue(1), issue(2)]]},
            "closing": {"1": [[pr(10, [LABEL10, LABEL11, "copilot"])]]},
        })
        self.assertEqual(result.returncode, 0, result.stderr)
        self.assertNotIn("[LABEL MISMATCH]", result.stdout)

    def test_truncated_pr_labels_are_fetched_from_all_pages(self):
        for labels, status in (([[{"name": "copilot"}], [{"name": LABEL10}]], 0),
                               ([[{"name": "copilot"}], [{"name": LABEL11}]], 1)):
            with self.subTest(labels=labels):
                result = self.run_checker({
                    "issues": {LABEL10: [[issue(1)]]},
                    "closing": {"1": [[pr(10, ["copilot"], truncated=True)]]},
                    "label_pages": labels,
                })
                self.assertEqual(result.returncode, status, result.stderr)

    def test_mismatches_and_missing_backports_are_both_reported(self):
        result = self.run_checker({
            "issues": {LABEL10: [[issue(1)]]},
            "closing": {"1": [[pr(10, [])]]},
            "sources": {LABEL11: [{
                "number": 20, "title": "Source change",
                "url": "https://github.com/dotnet/macios/pull/20",
                "baseRefName": "main",
            }]},
        })
        self.assertEqual(result.returncode, 1, result.stderr)
        self.assertIn("[LABEL MISMATCH]", result.stdout)
        self.assertIn("[MISSING]", result.stdout)
        self.assertIn("One or more backports are missing.", result.stderr)
        self.assertIn("issue backport labels are missing", result.stderr)

    def test_api_failure_is_not_reported_as_success(self):
        result = self.run_checker({"api_error": True})
        self.assertNotEqual(result.returncode, 0)
        self.assertIn("GitHub API unavailable", result.stderr)
        self.assertNotIn("All labeled pull requests", result.stdout)

    def test_help_does_not_call_github(self):
        result = self.run_checker({"api_error": True}, "--help")
        self.assertEqual(result.returncode, 0, result.stderr)
        self.assertIn("linked closing pull requests", result.stdout)


if __name__ == "__main__":
    unittest.main()
