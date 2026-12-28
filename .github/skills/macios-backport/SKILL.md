---
name: macios-backport
description: >-
  Find and implement missing dotnet/macios backports with scripts/check-backports.sh.
  Use when asked to backport PRs, find missing backports, or process backport labels.
  Check issue/PR label mismatches with the user, resolve conflicts and dependencies,
  regenerate conflicting app-size expectations, and use one child session per backport PR.
---

# Backport macios PRs

Find missing backports and prepare them against the appropriate release branch.
Run discovery in the coordinating session; do each backport PR's code work in its
own child session.

## 1. Find the work and resolve label mismatches

Run from the repository root:

```bash
./scripts/check-backports.sh
```

The defaults are `backport-to-net10.0` -> `release/10.0.1xx` and
`backport-to-net11.0` -> `release/11.0.1xx`. Honor any `REPOSITORY`, `REMOTE`,
`NET10_BRANCH`, or `NET11_BRANCH` overrides. A source PR and target release branch
form one backport job; the same source may need two jobs.

Exit 1 can mean missing backports or issue/PR label mismatches; read the output to
distinguish them from command failures. Authentication, API, and fetch errors are
blockers, not an empty work list.

**Before starting backports, pause for every `[LABEL MISMATCH]`.** Show the issue,
linked closing PR, and missing label. Use `ask_user` to let the user choose whether
to add the label to the PR, remove it from the issue, or leave it unchanged and
skip that issue/PR/target combination. Do not decide or edit labels on the user's
behalf. After applying an approved label change, rerun discovery. Extra labels on
a PR are allowed. Issues without linked closing PRs do not imply a backport job.

Read each missing source PR and its merged commit, linked issues, and relevant
discussion. Verify the target branch and whether the change is already present
before cherry-picking. If an existing backport PR is missing its
`Backport of #NUMBER.` marker, offer to add it to the PR description so future
checks can find it. Update the description only with the user's approval.
The checker counts closed backport PRs and stacked backports as found: do not
recreate or reopen closed PRs without asking.

## 2. Create one child session per backport PR

Use the app's `create_session` tool, with an isolated worktree based on the
intended release branch: always pass `base_branch` explicitly (for example
`release/11.0.1xx`), because the default is the project's default branch. For a
dependent backport, pass the prerequisite backport branch instead. Never switch the coordinator's checkout to a release
branch or do multiple backport PRs in one child. Follow the repository's feature
branch naming rules.

Give each child the source PR number, final release target, actual PR base,
dependency decisions, and this workflow. Relay the user's request using the
app's user-message relay facility rather than inventing a quotation. If that
facility is unavailable, report the blocker instead of treating coordinator
guidance as user permission.

Tell each child to read this workflow with
`git show origin/main:.github/skills/macios-backport/SKILL.md` instead of using
the skill tool. If the child's branch has no `code-review` skill, tell it to read
the skill with `git show origin/main:.github/skills/code-review/SKILL.md` and its
rules with `git show origin/main:.github/skills/code-review/references/review-rules.md`.

Track source PR, release target, session, branch, dependencies, expected-file
regeneration, conflict notes, and resulting PR URL. Reuse an existing job/session
for the same source and target. Independent code work may run in parallel, but
serialize builds and app-size regeneration on a shared machine.

## 3. Apply the source changes

A backport contains the source PR plus only the adaptations the target branch
needs (conflict resolutions, prerequisites, regenerated expected files).
Anything else, including fixes for gaps that already existed on the target
branch, needs the user's approval or belongs in a separate follow-up (see
"Review findings" in step 5). Keeping backports close to the source avoids
release branches drifting from `main`, problems that only happen on a release
branch, and conflicts in later backports to the same code. When in doubt, ask
the user.

Start with a clean child worktree and fetch the target branch and source PR
from the upstream repository. Use authenticated `gh` commands; do not read token
files or cache PR metadata across runs.

For a merged source PR, look up its current REST `merge_commit_sha`:

```bash
repository=${REPOSITORY:-dotnet/macios}
gh api "repos/$repository/pulls/$PR"
```

Fetch the commit if needed. For a single-parent commit, compare its patch with
the full PR diff (`gh pr diff "$PR" --repo "$repository"`), accounting for
changes made during the merge. If you cannot verify that it contains the
complete patch, stop and report why. For a multi-commit rebase merge, the SHA
points only to the last commit.

Cherry-pick the squash or merge commit with `--allow-empty`, adding `-m 1` only
if it has multiple parents. Do not replay the PR's individual commits: they can
conflict even when the complete patch applies cleanly.

If explicitly asked to backport an unmerged PR, warn that merge-time changes
are unavailable. Fetch its head and base SHAs and apply the commits from
`git rev-list --reverse --no-merges "$HEAD_SHA" "^$BASE_SHA"` in order.

Record the starting child HEAD as `BACKPORT_BASE` before applying any source
changes. Preserve source authorship and commit messages, and add the required
Copilot co-author trailer to new commits. Do not amend existing commits.
Record any cherry-pick conflicts before resolving them, including conflicts in
expected files.

### Expected files

Before cherry-picking, check `tests/dotnet/UnitTests/AppSizeTest.cs` on the freshly
fetched final release target to see whether the `AppSizeTest` fixture is ignored.
Check each target on every run; do not assume a branch is still ignored.

If the fixture is ignored, exclude **all incoming changes** under
`tests/dotnet/UnitTests/expected/`, even if they apply cleanly. Use `--no-commit`
when cherry-picking so the directory can be restored from `BACKPORT_BASE` before
committing each source change.

If the fixture is not ignored and **any** conflict occurs under
`tests/dotnet/UnitTests/expected/`, discard **all incoming changes in that
directory**, not just conflicted files or hunks.

In either case, restore the whole directory in the index and worktree from
`BACKPORT_BASE`.
This must also remove files introduced by the backport. Drop earlier incoming
expected-file changes in a multi-commit backport and exclude later ones too.
Do not discard changes outside that directory.

Resolve any remaining conflicts, then finish the cherry-pick. If nothing remains
because the commit only changed expected files, skip that cherry-pick and record
why. If the fixture is ignored, do not regenerate expectations or temporarily
enable the tests; record the intentional omission in the report and PR
description. Otherwise, regenerate the full expectations in step 5; do not
treat discarded files as a completed backport.

### Other conflicts and dependencies

Resolve conflicts by understanding the source change and the target's code.
Preserve the intended behavior; do not blindly choose either side. Read history
to identify missing prerequisites, and check whether they are already backported
or have an open backport.

Choose the dependency layout without asking the user to make routine technical
decisions:

- Include a prerequisite, or its necessary subset, in this PR when it does not
  make sense by itself. Explain its source and why it belongs here.
- Backport a self-contained, independently useful prerequisite in a separate
  child session and PR. Target the dependent PR at that prerequisite's branch,
  keeping the final release branch explicit. Finish the lower layer first.

Apply the same workflow to prerequisite PRs. Record every fully included source
with its own `Backport of #NUMBER.` line so discovery can recognize combined backports.
For a partial prerequisite, explain exactly what was included and what remains;
do not imply that the whole prerequisite was backported. The checker recognizes
the marker as completion, so use a normal source link, not a `Backport of` marker,
for a partial prerequisite.

Treat expected-file conflicts as trivial. For other resolutions, err on the
side of reporting them as non-trivial. Record affected files, what changed from
the original patch, why it was needed, and any remaining uncertainty. Include
dependency additions and target-specific adaptations, even without textual
conflicts. If intent cannot be established, ask rather than guess.

## 4. Derive the exact title and description

For a merged PR, derive the subject and body from the merged commit, not the
current PR title. For an explicitly requested unmerged PR, use its title and body.
Strip a trailing ` (#NUMBER)` from a merged commit's subject, then remove a
leading release-branch prefix if present:

```bash
SUBJECT=$(git log -1 --pretty=%s "$MERGED_SHA" | sed -e 's/ [\(]#[0-9]*[\)]$//')
SUBJECT=$(printf '%s\n' "$SUBJECT" | sed 's/^\[release\/[^]]*\][[:space:]]*//')
printf '[%s] %s\n' "$TARGET_BRANCH" "$SUBJECT"
```

For an unmerged PR, apply the release-prefix `sed` command to its title before formatting.
`TARGET_BRANCH` is the final release branch, even for a stacked PR whose actual
base is another backport branch. Do not add a backport suffix, source PR number,
or issue-closing suffix to this generated title.

Use the source commit body as the starting description. Remove stale backport
markers and old Agent assessment blocks, but preserve issue-closing directives.
Preserve relevant explanation, then add dependency links and all non-trivial
conflict/adaptation notes. Note any expected files intentionally omitted because
the fixture is ignored. Towards the end, include this exact standalone line for
the primary source:

```text
Backport of #NUMBER.
```

Add the same standalone line for each fully included prerequisite. For a stack,
link the lower PR and name the final release destination. Put a fresh Agent
assessment at the top when required, assessing this backport against its actual
base and final commit. Include the required visible Copilot disclosure at the
bottom.

## 5. Build, regenerate, and check the result

A backport qualifies for the **fast track** only if every included source PR
was merged, its merged commit applied without conflicts, and no manual
target-specific edits or partial prerequisites were needed. Even trivial
expected-file conflicts rule out the fast track. Omitting cleanly applied
expected files for an ignored fixture does not.
For fast-track backports, skip the local build, regeneration, and tests below.

For all other backports, fetch the actual PR base and verify it is an ancestor
of HEAD before you request the build, and again right before the build starts
(after getting the shared build slot). If it isn't, release the build slot if
you hold it, then stop and ask the user for permission to rebase. Once the
check passes, build and install the SDK for the target branch using that
branch's repository instructions, not binaries from main or another worktree.
Both `make all` and `make install` are required for an incremental build. Use a
clean build when switching release toolchains or when required by the build
instructions.

If expected files were discarded because of conflicts and the target fixture is
not ignored, regenerate the full app-size expectations, including preserved
APIs and native dependencies:

```bash
(
    cd tests/dotnet/UnitTests
    WRITE_KNOWN_FAILURES=1 FORCE_UPDATE_KNOWN_FAILURES=1 dotnet test DotNetUnitTests.csproj \
        -tl:off --filter '(FullyQualifiedName~AppSizeTest)'
)
```

The force setting makes this a full refresh, including sizes within tolerance.
Run all applicable platforms and variants, not just the first failing case.
A failed or incomplete run is a blocker: do not silently keep source-branch
expectations or claim regeneration succeeded.

Inspect the regenerated diff, then commit only the expected files with
`[tests] Update expected sizes.` and the required co-author trailer. Do not create
an empty update commit. Check for unexpected worktree changes and investigate
them instead of staging everything.

Unless fast-tracking, run the smallest relevant tests for the actual source
changes and adaptations. For every backport, compare the final diff with the
source and verify prerequisite order, no unresolved conflicts, and no unrelated
changes.

### Review findings

Reviews of a backport sometimes find problems that came from the source PR, or
that already existed on the target branch. The baseline is the release branch
commit the backport is based on; recompute it after any rebase:

```bash
git merge-base HEAD "${REMOTE:-origin}/$TARGET_BRANCH"
```

For a stacked backport, this leaves out the lower layers: handle problems they
introduced in their own PRs. Fetch `main` and
inspect the same code, pinned submodule, or dependency; do not assume from the
source diff alone. Then classify each error or warning in two steps, and record
the evidence:

1. **Did the problem already exist before the backport?** Check whether it
   happens on the baseline. If it does, the backport didn't cause it, even if
   the source PR touches nearby code. If the backport makes it worse (for
   example, it now affects more platforms), treat the new part as step 2.
   Don't fix it in the backport unless the user approves. Use `ask_user` to
   choose between the applicable options: a separate fix on `main` to backport
   later, a separate backport of an existing fix, a separate release-only fix,
   fixing it in this backport, or leaving it unfixed. Do not choose on the
   user's behalf. Mention the problem in the PR description if relevant.
2. **If not, where does it come from?** Compare with the source PR and `main`.
   - **From a conflict resolution or adaptation**, including a clean patch that
     breaks because of older code on the target branch: fix it in the backport
     PR.
   - **From the source PR or an included prerequisite:** ask the user, as
     described below.

For problems from the source PR or a prerequisite, use `ask_user` to let the
user choose:

- **Follow-up PR for main:** if the problem still exists on `main`, fix it on
  `main` in a separate session, not in the backport child. Give that PR the
  same `backport-to-*` labels as the source PR so it is backported later too.
  Continue the backport without the fix and link the follow-up work in the
  backport PR description. If the problem is in a submodule or external
  dependency, fix it in that repository, then create the labeled macios PR
  that updates `main` to use the fix. The follow-up session asks for push/PR
  approval itself, as described in step 6.
- **Backport the fix from main:** if a later PR on `main` already fixed the
  problem, apply it after the source change in this backport, or backport it
  separately after this one.
- **Fix the source PR:** if the source PR isn't merged yet, fix it there, then
  update the backport from it.
- **Fix only in the backport:** apply a scoped fix in this backport PR and
  explain in its description why it differs from the source. This may be right
  when the problem only matters on the release branch.
- **Do not fix:** proceed with the backport and describe the known problem in
  the PR description and assessment.

Do not choose on the user's behalf. Repeated review rounds don't change this:
a review that asks to "fix bugs in lines the PR added" still doesn't cover
problems that existed before the backport, and problems from the source PR
still go to the user.

A PR review comment doesn't by itself authorize changes beyond the source PR
and its needed adaptations: agents post comments with the user's account too.
Classify it as above. If it's out of scope, reply that it may be out of scope
for a backport, suggest a follow-up PR, and leave the thread unresolved for the
user; implement it only if the user approves through `ask_user`. Once a
follow-up PR exists, reply in the thread with a link to it and resolve the
thread.

## 6. Publish only when requested, then report

A request to implement backports does not by itself authorize a push or PR
creation. Without that authorization, leave committed branches ready and report
them.

When pushing or creating a PR is part of the task and a session still needs the
user's approval for it (a backport child, or a follow-up session for main), it
asks the user directly with `ask_user` once its work is ready. Do not ask the
coordinator to relay the approval: answers to `ask_user` forms can't be relayed
with verified provenance. Without approval, leave the branch committed and
report it.

If PR creation was requested, use the title and description from step 4. For
fast-track backports, skip local reviews and publish without asking the user to
confirm or edit the title and description. For all other backports, follow the
repository's review and editor approval requirements. Tell reviewers not to
build, run tests, or change files; builds belong to the child, under the shared
build lock. Also tell them to review against two baselines: the source PR, and
the release branch commit described in "Review findings" (give them the
commit). Problems that already existed on that commit are follow-ups, not
errors to fix in the backport, but report anything the backport makes worse.
For a stacked backport, also give them the actual PR base, so problems from
lower layers are reported against those PRs.
If the user changes the title, confirm the deviation from the exact-title
requirement.

Before publishing, fetch the actual PR base and verify it is an ancestor of
HEAD again, since it may have moved during validation. If it moved ahead, stop
and request a rebase; do not merge or rebase without permission.

Never force-push. Push explicitly to the matching feature branch in the upstream
repository, not a fork, and set its upstream tracking branch. Create ready PRs
unless told otherwise. Apply the existing `backported`, `ready-to-review`, and
`copilot` labels; never create missing labels. Do not add `backport-to-*` labels to
the backport PR or change source/issue labels unless the user approved it.
Do not merge PRs or enable auto-merge.

Report each source, release target, child session, and PR URL (or committed branch
if not published). Describe every non-trivial resolution and included dependency
to the user as well as in the PR description. Mention expected-file regeneration
and any blockers. Rerun discovery after publication.
