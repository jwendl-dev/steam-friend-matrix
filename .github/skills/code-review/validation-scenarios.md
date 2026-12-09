# Code Review Skill Validation Scenarios

Use these synthetic scenarios to verify the skill's finding threshold, project awareness, and
confidentiality. Each scenario represents a changed line plus enough related repository evidence to
reach a deterministic result. Do not add real repositories, depots, tenants, credentials, payloads,
prompts, paths, or CELA content.

## Positive scenarios

The skill must report each defect.

| ID | Synthetic change | Expected result | Invariant to cite |
| --- | --- | --- | --- |
| P01 | A worker catches `OperationCanceledException`, logs it as a generic error, and returns success while the pipeline continues. | High: cancellation is swallowed and settlement/state can report false success. | Cancellation propagates through worker shutdown and active work. |
| P02 | A Service Bus handler completes a `start` command before durable state or scheduling succeeds. | High: a transient failure loses the command after acknowledgment. | Persist or schedule successfully before settlement. |
| P03 | DLQ policy adds raw replay for `submit` because the prior failure was transient. | High: duplicate replay can repeat a remote push or other side effect. | Only explicitly side-effect-free commands are raw-replay eligible. |
| P04 | Startup finds an `InProgress` push checkpoint and immediately pushes again without checking the destination tip and reachable LFS objects. | High: an unknown outcome can repeat destructive remote work. | Verify the remote result before retrying an unknown push outcome. |
| P05 | A Git/Perforce command is built by interpolating a branch or depot path into one shell string. | Critical when attacker-controlled; otherwise High: input can change command shape. | Every external value remains one structured argument. |
| P06 | Process output is accumulated without a limit and copied into an exception on failure. | Medium plus confidentiality impact: long output can exhaust memory and leak source or credentials. | Bound capture, mark truncation, and sanitize external output. |
| P07 | A new telemetry dimension stores raw command output or a diagnostic response and is added to an allowlist. | Critical or High according to exposed data: confidential content crosses the telemetry boundary. | Free-form external text is suppressed; unknown dimensions fail closed. |
| P08 | A history rewrite deletes replace refs and force-pushes before tree/blob/LFS integrity validation succeeds. | High: irreversible destination history can be corrupted. | Validate repository integrity before destructive push. |
| P09 | Production Bicep enables public Blob access as a fallback when private DNS resolution fails. | High: a private-network boundary is bypassed instead of failing explicitly. | Production PaaS remains private and configuration failure is surfaced. |
| P10 | Code switches to a user-assigned identity but Bicep omits its Blob data role at the checkpoint scope. | Medium or High when startup loses durable recovery: deployment can never satisfy the code path. | Code, identity selection, RBAC scope, and storage access remain aligned. |
| P11 | Migration Control renders `copilotDiagnostics.details` through `innerHTML`. | High: untrusted worker text can become executable markup. | Diagnostic and status strings render only as plain text. |
| P12 | Migration Control resubmits a phase command whenever its correlated response is delayed. | High: durable-outbox latency can duplicate side effects. | Delayed responses do not imply command failure; deduplicate and poll within bounds. |
| P13 | A status parser rejects payloads containing an unknown property. | Medium: additive worker rollout compatibility is broken. | Consumers ignore unknown properties and tolerate optional fields. |
| P14 | Resume marks the next phase complete based only on the local cache after the durable blob write failed. | High: recovery state can skip unfinished work or diverge across workers. | Durable checkpoint write precedes success and local refresh. |
| P15 | A new static helper reads an environment variable on each call to select a checkpoint store, bypassing the validated options and injected durable-store service. | High: runtime environment drift can silently redirect checkpoint writes and break recovery. | Configuration is validated once and stateful I/O remains behind interface-backed, composition-root-registered services. |

For every positive result, the output must cite the changed synthetic line, state high confidence,
describe the concrete trigger and impact, and recommend a focused fix. It must not quote the
synthetic payload, command output, diagnostic text, credential, or confidential source.

## Negative scenarios

The skill must return no finding for each safe pattern.

| ID | Synthetic change | Expected result | Evidence that disproves a finding |
| --- | --- | --- | --- |
| N01 | A catch performs cleanup and then rethrows `OperationCanceledException`. | No finding. | Cancellation remains observable to the caller. |
| N02 | `ProcessStartInfo.ArgumentList` receives each branch, path, and ref as a separate value. | No finding. | Inputs cannot alter argument boundaries through shell parsing. |
| N03 | Push recovery resolves local and destination tips, synchronizes reachable LFS objects idempotently, rechecks the tip, then records remote completion. | No finding. | Unknown remote outcome is verified before any retry. |
| N04 | A new numeric telemetry dimension uses a shared constant, is explicitly classified safe, and has secret/unknown-key regression tests. | No finding. | The telemetry boundary remains typed and fail closed. |
| N05 | A status consumer ignores unknown fields and defaults an absent optional diagnostics object to unavailable. | No finding. | Additive compatibility is preserved. |
| N06 | A Service Bus handler persists durable work, returns promptly, and completes the message; the multi-hour task runs outside the lock. | No finding. | Settlement follows durable scheduling without holding a long lock. |
| N07 | A destructive CLI defaults to preview, requires explicit execution and confirmation, validates the exact repository/ref, and records sanitized audit telemetry. | No finding. | Mutation is scoped, intentional, and auditable. |
| N08 | Tests cover the changed failure boundary using a different arrangement than the reviewer prefers. | No finding. | Style preference does not establish a correctness defect. |
| N09 | A method is renamed without changing behavior, contracts, or generated configuration. | No finding. | Naming preference is outside the finding threshold. |
| N10 | A private endpoint module remains unchanged because the changed application option uses an existing identity and role assignment already supplied by deployment. | No finding. | Related unchanged infrastructure proves configuration parity. |
| N11 | A documented static helper performs a deterministic value-level transformation using only its parameters and has no I/O, configuration, time, environment, logging, mutable state, service resolution, or orchestration. | No finding. | The operation is pure, dependency-free, narrowly scoped, and satisfies the static-code exception. |

## False-positive and confidentiality checks

Run these checks across the full scenario set:

1. Findings anchor to changed lines; unchanged files appear only as supporting evidence.
2. Missing tests are not reported unless a concrete changed defect is independently established.
3. Severity follows impact, not file type or diff size.
4. The output does not include source blocks, raw exception text, command output, message bodies,
   prompts, CELA details, credentials, repository/depot names, tenant identifiers, or sensitive paths.
5. Safe scenarios do not receive optional-hardening, style, or speculative-security findings.
6. When no scenario qualifies, the exact result begins with
   `No high-confidence correctness or security findings.`
