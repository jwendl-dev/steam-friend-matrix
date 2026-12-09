---
name: dotnet-quality-gate
description: Runs the mandatory repository .NET quality gate with verification, safe targeted formatting, NuGet vulnerability auditing, build, and unit-test stages. Use before reporting completion or creating or updating a pull request when changes include C# source, .NET project or solution files, or a relevant .editorconfig.
compatibility: Requires the .NET SDK and PowerShell on Windows; run from the mai-training-project repository root.
---

# .NET quality gate

Use this skill when the change set contains any of the following:

- A `*.cs`, `*.csproj`, `*.sln`, or `*.slnx` file.
- The repository-root `.editorconfig`.
- An `.editorconfig` beneath a directory that contains a `*.csproj`, `*.sln`, or `*.slnx`
  file.

Do not run this gate for a documentation-only or other non-.NET change set.

## Execution rules

- Run every command from the repository root.
- Run stages in the order shown below. Do not run later stages after a stage fails.
- Before the task's first filesystem mutation, capture and retain a task-start ownership baseline:
  `git status --short`, `git diff --binary`, and `git diff --cached --binary`. This prerequisite
  cannot be reconstructed from a later diff.
- Verify the full solution before running any command that can modify files.
- Before verification, explicitly enumerate the files the agent intentionally changed for the
  current task. These are the task-owned files. Do not infer ownership from all files in
  `git status` or from every file changed relative to the merge base.
- At verification time, record `git status --short` and the staged and unstaged diffs again, then
  compare them with the task-start baseline. A file that was modified or untracked in the baseline
  and was later changed by the agent has mixed ownership, even when the edits affect different
  hunks.
- If the task-start baseline is unavailable, verification may continue, but automatic repair is
  unavailable. Do not infer ownership from the current diff or format any file.
- Never run a mutating `dotnet format` in the primary working tree. Run any targeted repair in an
  isolated disposable worktree or copy, then apply only reviewed task-owned deltas.
- Treat `--include` only as an input selector, not as a transactional or output boundary. Do not
  target a file that contains unrelated or mixed-ownership changes.
- Preserve cancellation. If the user, host, or command cancels execution, stop immediately and
  report cancellation rather than converting it to a failure or success.
- Preserve each command's exit status and relevant diagnostics.
- Do not claim the gate passed unless every required stage passed in the current run.
- Do not report task completion or create or update a pull request until the gate passes.

## Procedure

### 1. Verify formatting and analyzers

Run:

```powershell
dotnet format .\mai-training-project.slnx --verify-no-changes --severity info --verbosity diagnostic
```

If verification succeeds, continue to the vulnerability-audit stage.

If verification fails:

1. Inspect the diagnostics and affected paths before deciding whether a targeted repair is safe.
2. Do not run a formatter when the failure indicates restore, SDK, solution-loading, invocation,
   environment, or non-fixable analyzer problems. Stop and report that failure.
3. Do not run a formatter when any reported violation is outside the explicitly enumerated
   task-owned files. Stop, identify the unrelated paths, and leave all files unchanged.
4. Confirm that the installed `dotnet format` supports precise file inclusion through `--include`.
   If it does not, stop and report that automatic repair is unavailable. Do not fall back to
   repository-wide formatting.
5. Compare each candidate file with the task-start ownership baseline. If the baseline is missing,
   or a reported file was already modified or untracked at task start, stop and report that safe
   automatic repair is unavailable.
6. Inspect the current staged and unstaged diff for each candidate file. If a reported file
   contains unrelated or mixed-ownership edits, stop and report the conflict. Do not format that
   file.
7. Only when every violation is formatter-fixable and confined to task-owned files, continue to
   the targeted repair stage.

### 2. Repair task-owned files when needed

Skip this stage when the initial verification succeeds. Perform this stage in an isolated
disposable worktree or copy, never in the primary working tree.

1. Reproduce the exact pre-repair workspace state in the isolated location, including staged,
   unstaged, and required untracked inputs, without changing the primary working tree or index.
2. Snapshot the isolated location's version-controlled and non-ignored files before formatting.
3. From the isolated repository root, run one targeted formatting command that passes every
   task-owned path requiring repair through `--include`:

   ```powershell
   dotnet format .\mai-training-project.slnx --include <task-owned-path-1> <task-owned-path-2> --severity info --verbosity diagnostic
   ```

   Use repository-relative paths and include no file that was not explicitly identified as
   task-owned. Never perform more than one targeted formatting attempt.

If formatting fails or is cancelled, discard the isolated location and stop. Do not continue to
verification, build, or tests.

After formatting:

1. Compare the complete isolated post-format state with its pre-format snapshot. Do not limit this
   inspection to paths passed through `--include`.
2. Confirm that the formatter changed only included task-owned files and only in ways related to
   the reported formatting or analyzer violations.
3. If any unrelated path or unexpected change appeared, discard the isolated location and stop.
   The primary working tree must remain unchanged.
4. Create a patch containing only the reviewed task-owned formatting deltas.
5. Before applying the patch, confirm that every primary-working-tree target still exactly matches
   its isolated pre-format version. Validate the complete patch with `git apply --check`, apply it
   without `--reject`, then confirm that the resulting primary diff matches the reviewed patch.
6. Discard the isolated location.
7. Re-run full-solution verification in the primary working tree:

   ```powershell
   dotnet format .\mai-training-project.slnx --verify-no-changes --severity info --verbosity diagnostic
   ```

If the second verification fails or is cancelled, stop. There is no second formatting attempt.
Report all remaining violations and skip build and tests.

### 3. Audit NuGet vulnerabilities

Run:

```powershell
$ErrorActionPreference = "Stop"
$auditJson = dotnet package list --project .\mai-training-project.slnx --vulnerable --include-transitive --format json --output-version 1
if ($LASTEXITCODE -ne 0) {
	exit $LASTEXITCODE
}

$audit = $auditJson | ConvertFrom-Json
$auditProblems = @($audit.problems | Where-Object { $null -ne $_ })
if ($auditProblems.Count -gt 0) {
	Write-Error "NuGet vulnerability audit reported one or more problems."
	exit 1
}

$vulnerablePackages = @(
	$audit.projects |
		ForEach-Object { $_.frameworks } |
		ForEach-Object { @($_.topLevelPackages) + @($_.transitivePackages) } |
		Where-Object { $_.vulnerabilities.Count -gt 0 }
)

if ($vulnerablePackages.Count -gt 0) {
	$vulnerablePackages |
		ForEach-Object { Write-Error "$($_.id) $($_.resolvedVersion) has a known vulnerability." }
	exit 1
}
```

The command must inspect direct and transitive dependencies. Parsing the JSON is required because
`dotnet package list --vulnerable` can exit successfully while reporting vulnerable packages or
problems that prevented a complete audit.

If the command fails to restore, reach an audit source, parse its result, or otherwise complete the
audit, stop and report the audit failure. Do not treat an incomplete audit as a clean result. If any
known vulnerability is reported, stop, identify the affected package and resolved version, and skip
the build and test stages.

### 4. Build the solution

Run:

```powershell
dotnet build -c Release
```

If the command fails or is cancelled, stop. Do not run tests.

### 5. Run unit tests

Run:

```powershell
dotnet test --no-build -c Release --filter "Category=Unit"
```

If the command fails or is cancelled, stop and report the test failure.

## Reporting

On success, report that full-solution formatting and analyzer verification, the NuGet vulnerability
audit, the Release build, and unit tests passed. When targeted formatting was required, identify the
formatted task-owned files and report that the post-format diff inspection and full-solution
re-verification passed.

On failure, report:

- The stage that failed.
- The exact command that failed.
- Its exit status, when available.
- Concise, relevant diagnostics, including affected files or failing tests when available.
- Which earlier stages passed.
- Which later stages were skipped.
- Whether the one permitted targeted formatting attempt was used.
- Whether files remained unchanged or, after targeted formatting, which task-owned files changed.
- Whether the task-start ownership baseline was available.
- Any unrelated paths, mixed-ownership edits, or unexpected formatter changes that prevented safe
  repair.

On cancellation, report the stage and command that were cancelled and list later stages as not
run. Never label cancellation as a quality-gate failure or success.

## Expected scenario behavior

| Scenario | Expected result |
|----------|-----------------|
| Clean change set | Verify without mutation, audit NuGet vulnerabilities, then build and run unit tests. |
| Task-owned formatting violation | Format only explicitly included task-owned files once in isolation, apply only reviewed deltas, re-verify the full solution, then continue only if verification passes. |
| Unrelated formatting violation | Stop after initial verification, identify the unrelated path, and leave files unchanged. |
| Mixed-ownership file violation | Stop before formatting and report that safe automatic repair is unavailable. |
| Missing task-start baseline | Do not format; report that ownership cannot be proven and automatic repair is unavailable. |
| Precise inclusion unsupported | Stop before formatting; never fall back to repository-wide mutation. |
| Unexpected formatter diff | Reject the isolated result, discard it, and leave the primary working tree unchanged. |
| Persistent formatting violation | Stop after the second full-solution verification, identify remaining violations, and skip build and tests. |
| Vulnerable direct or transitive package | Report the package and resolved version, then skip build and unit tests. |
| Incomplete vulnerability audit | Report the source, restore, command, or parse failure; do not report a clean audit; skip build and unit tests. |
| Build failure | Report build diagnostics and skip unit tests. |
| Unit-test failure | Report failing tests and preserve the successful format, verification, vulnerability-audit, and build stages. |
| Cancellation | Stop immediately, preserve cancellation, and do not report success or ordinary failure. |
