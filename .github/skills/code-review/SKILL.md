---
name: code-review
description: Review this repository's pull requests, branches, diffs, staged changes, or working-tree changes for high-confidence correctness and security defects. Use for changes involving the .NET solution, tests, Spectre.Console CLIs, Windows Worker Service, Azure SDK or Bicep integrations, deployment automation, Git or Perforce operations, or the Node.js Migration Control extension.
---

# Project-aware code review

Review the complete change set as a correctness and security investigation, not as a generic style
checklist. Report only defects introduced or exposed by changed lines whose failure mode can be
demonstrated from repository evidence.

## Required input

Accept one of:

- a pull request;
- a branch or commit range;
- a supplied diff;
- staged, unstaged, or combined working-tree changes.

Determine and state the comparison base. If the requester supplied only selected files or a partial
diff, disclose that limitation and do not infer safety for omitted changes. Never request or print
credentials, raw Service Bus bodies, proprietary source blocks, CELA content, prompts, customer
data, or sensitive local paths.

## Review workflow

1. Inventory every changed file and hunk. Include renames, deletions, generated configuration,
   workflows, Bicep, documentation, tests, and the Node.js extension.
2. Read the applicable files under [`../../instructions/`](../../instructions/README.md). Treat
   those files as current file-scoped standards; do not substitute a generic language checklist.
3. Map changed code to its runtime role:
   - `CodeCleanupTool.Core`: scanning, repository operations, shared models, and Azure integrations;
   - `CodeCleanupTool.MigrationCli`: local Spectre.Console migration and cleanup commands;
   - `CodeCleanupTool.OrchestrationCli`: Service Bus control, status, recovery, and DLQ operations;
   - `CodeCleanupTool.Worker`: Windows service, command listener, pipeline, watchdog, checkpoints,
     external processes, and telemetry;
   - `tests/`: xUnit, Moq, and FluentAssertions regression coverage;
   - `deploy/`, workflows, and configuration: managed identity, RBAC, private networking, and
     production topology;
   - `.github/extensions/migration-control/`: Node.js canvas, Service Bus and CLI adapters, and safe
     operating modes.
4. Trace changed behavior through callers, implementations, state transitions, external side
   effects, contracts, and tests. Inspect related unchanged code only to prove or disprove a
   concrete failure caused by the diff.
5. Identify the invariants affected by the change and apply the relevant passes below.
6. Inspect validation evidence and existing tests. A passing test is evidence, not proof, when it
   omits the changed failure boundary.
7. Try to disprove each candidate finding. Suppress it unless the changed code has an actionable,
   line-citable defect with a realistic trigger and impact.
8. Run the smallest existing read-only test, build, or linter that covers a suspected finding when
   execution is available. Follow the mandatory .NET quality gate in
   [`general.instructions.md`](../../instructions/general.instructions.md) for a C#/.NET change set.
9. Return findings ordered by severity. If none qualify, say so and briefly identify any material
   validation gap without presenting the gap as a defect.

Do not modify files, post comments, run destructive commands, contact external services, replay
messages, or expose repository contents as part of a review. Read-only local builds and tests are
allowed when the environment and request permit them.

## Cross-surface inspection

When behavior crosses a boundary, inspect all affected surfaces even if only one is changed:

| Changed behavior | Related evidence to inspect |
| --- | --- |
| Public model, enum, JSON, or Service Bus contract | Producers, consumers, compatibility defaults, serialization tests, and [`worker-status-contract.md`](../../../docs/architecture/worker-status-contract.md) |
| Worker command or lifecycle transition | Listener settlement, durable state, phase ordering, resume paths, watchdog behavior, and [`migration-job-state-lifecycle.md`](../../../docs/architecture/migration-job-state-lifecycle.md) |
| Checkpoint or recovery behavior | Inbox/outbox, lease/fencing, blob and local ordering, ETag concurrency, startup failure behavior, retention, and [`checkpoint-recovery.md`](../../../docs/architecture/checkpoint-recovery.md) |
| Azure SDK access or configuration | Options validation, managed identity, RBAC, private endpoints, DNS, Bicep parameters, workflows, and environment parity |
| Git, Git LFS, or Perforce execution | Argument construction, credentials, child-process ownership, retries, checkpoints, destructive operations, and repository validation |
| Telemetry, logging, diagnostics, or UI display | Classification, redaction, truncation, hashing, untrusted text rendering, and [`worker-telemetry-data-classification.md`](../../../docs/architecture/worker-telemetry-data-classification.md) |
| `migration-control` extension | Worker contract compatibility, Service Bus semantics, browser safety, state persistence, and focused tests under `../../extensions/migration-control/test/` |
| CLI option or operational procedure | Spectre.Console binding/validation, orchestration behavior, README/runbook accuracy, and tests |

## Project-specific review passes

Apply only passes relevant to the diff.

### .NET, CLIs, workers, and tests

- Confirm nullable annotations and guards preserve the real contract; do not accept `!` or broad
  fallbacks that hide an invalid state.
- Follow cancellation end to end. `OperationCanceledException` must not be absorbed or converted
  into success, retry, or a generic failure. Long-running SDK, process, and I/O calls must receive
  the appropriate token.
- Detect sync-over-async, orphaned tasks, disposal races, unobserved background failures, timer or
  event-handler leaks, and worker shutdown paths that leave a process, message lock, or state
  mutation active.
- Verify options fail explicitly when required configuration is absent or invalid. A worker must
  not start in a less durable, less private, or less authenticated mode by accident.
- For Spectre.Console commands, inspect settings validation, exit codes, cancellation, dry-run or
  preview behavior, confirmation for mutation, and parity between displayed intent and execution.
- Inspect each new or expanded static helper for hidden I/O, configuration, time, environment,
  logging, mutable state, service resolution, or growing orchestration. Trace those responsibilities
  to interface-backed collaborators, constructor injection, and composition-root registration.
- Treat a static helper as a finding only when the changed design creates a concrete correctness,
  security, configuration, lifecycle, concurrency, or test-boundary failure. Pure, dependency-free,
  narrowly scoped operations with the required rationale are not findings; abstraction preference
  alone remains below the reporting threshold.
- Inspect xUnit/Moq/FluentAssertions tests for the changed invariant, including failure and
  cancellation paths. Mocks must not bypass the behavior under review, and call-count-only
  assertions do not prove the resulting state.
- Account for .NET 10, nullable reference types, and analyzers-as-errors.

### Azure Service Bus and durable execution

- Trace each command from receive through validation, persistence or scheduling, response
  publication, and settlement. A multi-hour migration must not remain inside a message lock.
- Distinguish a Service Bus `commandId` idempotency key from a correlation ID.
- Verify success is persisted before completion and failure classification selects the correct
  complete, abandon, defer, or dead-letter action. Partial state must not be acknowledged as
  success.
- Treat delivery as at least once. Retries, lock loss, worker restarts, duplicate responses, and
  replay must not repeat destructive or costly work.
- Check lock renewal, max-delivery behavior, stable dead-letter reasons, bounded receives, duplicate
  response suppression, and correlation-preserving status responses.
- Raw replay is safe only for explicitly allow-listed side-effect-free commands. Review changes
  against [`migration-dead-letter-runbook.md`](../../../docs/architecture/migration-dead-letter-runbook.md).
- Ensure transient retry is bounded and permanent, configuration, or state-conflict failures do not
  loop. Preserve message and operation correlation without exposing payloads.
- Confirm outbox or checkpoint publication retries do not rerun the command handler.

### Checkpoint, resume, and migration state

- Treat the regional blob checkpoint as authoritative and the local file as a cache. Durable writes
  must precede success and local refresh.
- Preserve inbox/outbox idempotency, lease ownership, fencing, and ETag concurrency so stale or
  duplicate workers cannot repeat work or overwrite newer state.
- Do not silently continue when configured durable storage is unavailable, unauthorized, or
  malformed.
- Use explicit lifecycle and phase ordering; enum numeric values do not define execution order.
- A resume or retry must begin at a persisted safe boundary, skip completed phases, retain required
  retry metadata, and avoid replaying unknown external side effects.
- An unknown push outcome requires destination and reachable Git LFS verification before another
  push. Do not infer failure from a missing local completion record.
- Force restart, cleanup, reset, rewrite, filter, push, and disk deletion paths require quiescence,
  explicit intent, scope validation, and preserved recovery evidence.

### Child processes, Git, Git LFS, and Perforce

- Prefer structured argument APIs such as `ProcessStartInfo.ArgumentList`. Verify every user,
  repository, branch, ref, path, exclude, remote, and Perforce value remains one argument through
  all wrappers. Shell concatenation or hand-quoting is a finding when input can alter command shape.
- Credentials must not appear in arguments, command text, environment dumps, exception text, or
  captured output. Passwords and tickets use the repository's credential services and standard
  input paths.
- Confirm timeout and cancellation terminate the owned process tree, await output readers, dispose
  handles, and surface termination failure. Avoid PID-only actions that can target a reused process.
- Bound stdout and stderr, preserve the diagnostic tail or explicit truncation signal, and prevent
  producer/consumer deadlocks. Never include raw external output in telemetry or review findings.
- Retrying Git or Perforce operations requires an idempotent command or verified state.
  Authentication renewal must not restart destructive history work.
- Deletion and force restart must resolve canonical paths, enforce a strict configured child
  directory, and refuse roots or out-of-scope paths.
- Destructive history operations must use the intended refs and repository, preserve changelist
  coverage, commit ordering, graft integrity, branch tips, LFS reachability, and resume checkpoints,
  and fail before push when an invariant is unproven.
- Review repository initialization against
  [`repo-init-guide.md`](../../../docs/architecture/repo-init-guide.md) and
  [`p4-to-git.md`](../../../docs/issues/p4-to-git.md), including resume, large-file, Git LFS,
  long-path, and Perforce authentication behavior.

### Identity, storage, networking, and deployment

- Prefer managed identity or `AzureCliCredential` where the architecture requires them and use
  least-privilege data-plane roles. Flag new secrets, connection strings, broad roles, role
  assignments at the wrong scope, or configuration paths that bypass identity.
- Confirm Key Vault, Blob Storage, Service Bus, SQL, and monitoring access has matching RBAC and the
  correct user-assigned identity in code, Bicep, and deployed configuration.
- Production Azure PaaS access must retain private endpoints, private DNS zones and links,
  public-network disablement, firewall rules, and required VNet integration. Inspect
  [`bicep.instructions.md`](../../instructions/bicep.instructions.md).
- Check dependencies and rollout ordering when identity, RBAC, DNS, endpoints, worker configuration,
  or VM deployment changes. A successful deployment alone does not prove data-plane access, and dev
  defaults must not silently weaken production.
- Do not report a missing deployment change until the code path demonstrably requires it and no
  existing module or workflow supplies it.

### Secrets, confidential data, licensing, and telemetry

- Treat source, history, customer identifiers, CELA material, credentials, prompts, command output,
  message bodies, paths, URLs, exception text, and diagnostic details as sensitive at external
  boundaries.
- Telemetry is fail-closed: use typed events and shared constants, classify every new dimension,
  drop unknown keys, hash only approved correlation identifiers, suppress free-form text, redact
  before truncation, and avoid original exception instances or stacks.
- Logs, CLI output, GitHub issues, review comments, diagnostics, and UI surfaces must not reveal raw
  secrets or confidential content. Sanitized counts, stable reason codes, bounded fingerprints,
  and categories are preferred.
- Verify secret scanning, CELA and licensing decisions, manifests, and history-cleaning results
  cannot be bypassed by a resume, alternate command, new file type, or failure fallback.
- Never reproduce a sensitive value in a finding. Identify the data class and source location only.

### Migration Control extension

- Treat worker status payloads as additive: ignore unknown properties and tolerate optional fields
  from older workers. Do not narrow accepted state unless coordinated across producer, consumer,
  deployment, and tests.
- Deduplicate responses by message ID and preserve correlation for bounded polling. Do not mistake a
  delayed durable-outbox response for command failure and resubmit side effects.
- Preserve safe mode, backend parity, non-destructive peeks, and explicit confirmation before a
  send.
- Render all worker, Azure, diagnostic, error, title, and persisted values as untrusted plain text.
  Never insert them as HTML or executable URLs.
- Bound in-memory and persisted data, retries, polling, output, and subscriptions. Dispose Service
  Bus clients and receivers and stop timers or listeners on cancellation or canvas teardown.
- Require focused `node:test` coverage for changed parsing, contract, state, error, or UI behavior.
  Existing test conventions are represented by `.github/extensions/migration-control/test/`.

## Finding threshold and severity

Report a finding only when all are true:

1. A changed line introduces or exposes the defect.
2. Repository evidence establishes the affected invariant.
3. A realistic input, state, failure, or concurrency sequence triggers it.
4. The impact is correctness, security, confidentiality, data or repository integrity,
   availability, or material operator harm.
5. A focused correction and regression-test expectation are possible.

Use these severities:

| Severity | Criteria |
| --- | --- |
| Critical | Likely credential or confidential-data disclosure, arbitrary command execution, or irreversible widespread repository or data corruption. |
| High | Destructive work can repeat, durable state or remote history can corrupt, authorization or private-network boundaries can be bypassed, or normal operation can lose or incorrectly settle commands. |
| Medium | A realistic edge or failure path causes incorrect state, bounded data loss, stuck processing, resource leakage, broken compatibility, or misleading operator action. |
| Low | A limited but concrete correctness defect with small impact. Do not use Low for style, naming, refactoring preference, or optional hardening. |

Confidence must be high enough to explain the exact trigger from the diff and repository. Do not
report:

- formatting, naming, comment, abstraction, or refactoring preferences;
- speculative vulnerabilities without a reachable data or control path;
- missing tests without an independently demonstrated defect;
- unchanged pre-existing issues;
- analyzer or build failures that are not caused by the change;
- intentional behavior documented by an authoritative contract;
- an issue already prevented by a caller, validator, sanitizer, checkpoint, or focused test.

## Validate findings

Before reporting a finding:

1. identify the changed line and execution path;
2. confirm the problematic input or state is reachable;
3. compare the behavior with a source contract, existing test, or API semantics;
4. explain the observable impact;
5. verify the issue is not already prevented elsewhere; and
6. propose the smallest safe correction and a regression test.

## Output contract

For each finding provide:

```text
[Severity] Short imperative title
Location: relative/path:changed-line
Confidence: High
Invariant: repository contract or safety property
Failure: concrete trigger and resulting impact
Fix: focused correction and regression-test expectation
```

Cite the smallest changed line range needed to understand the defect. Findings may reference
unchanged code as evidence but must anchor to a changed line. Do not paste proprietary code or
sensitive values; paraphrase the behavior. Keep remediation narrowly scoped and do not turn a
finding into a redesign proposal.

If no findings meet the threshold, return:

```text
No high-confidence correctness or security findings.
```

Then, only when material, add a short `Validation gap` note that is clearly not a finding. Do not
include praise.

## Authoritative references

- [Migration CLI](../../../src/CodeCleanupTool.MigrationCli/README.md)
- [Orchestration CLI](../../../src/CodeCleanupTool.OrchestrationCli/README.md)
- [Worker architecture](../../../src/CodeCleanupTool.Worker/README.md)
- [Migration Control](../../extensions/migration-control/README.md)
- [Worker status contract](../../../docs/architecture/worker-status-contract.md)
- [Perforce-to-Git lessons learned](../../../docs/issues/p4-to-git.md)
- [Validation scenarios](validation-scenarios.md)
