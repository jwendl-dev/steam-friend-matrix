---
applyTo: ".github/workflows/**/*.yaml"
---

# GitHub Actions and Azure Deployment Instructions

Apply these rules to every active GitHub Actions workflow. When a workflow authenticates to Azure,
deploys Azure resources, or promotes an artifact into an Azure environment, also apply the
conditional Azure deployment rules below. Use the
[`github-actions-authoring-validation`](../skills/github-actions-authoring-validation/SKILL.md)
skill for the authoring and validation procedure and the
[`azure-github-actions-deployment`](../skills/azure-github-actions-deployment/SKILL.md) skill for
Azure deployment design or execution.

Optimize decisions in this order:

1. Security and correctness.
2. Total cost of ownership, including runner, maintenance, operational, and Azure resource costs.
3. Human review and auditability.
4. Reuse of trusted actions and existing repository automation.

## Workflow boundaries and structure

- Use `.yaml`, not `.yml`, and keep active workflows directly in `.github/workflows/`; GitHub does
  not load workflows from subdirectories.
- Give workflows, jobs, and steps specific names. Make inputs, outputs, dependencies, environment
  boundaries, permissions, timeouts, concurrency, and failure behavior explicit.
- Restrict triggers with the narrowest practical event, branch or tag, activity type, and path
  filters. Deployment workflows must not run privileged work for untrusted pull-request code.
- Do not use `pull_request_target` or a privileged `workflow_run` to check out or execute untrusted
  code, scripts, artifacts, or action definitions. If either trigger is unavoidable, document the
  trust boundary and keep the privileged job from consuming attacker-controlled content.
- Set `permissions: {}` or a minimal read baseline, then grant each job only the permissions it
  needs. Grant write permissions at job scope, not workflow scope, unless every job requires them.
- Add `timeout-minutes` to every job. Use step-level timeouts or move long-running logic into a
  tested script when one command can block independently.
- Use concurrency groups for deployment, release, mutation, and supersedable validation workflows.
  Cancel superseded read-only validation, but do not cancel an in-progress state-changing operation
  unless interruption and recovery are proven safe.

## Reuse and dependency provenance

- Search existing workflows, callable workflows, composite actions, and tested repository scripts
  before adding automation. Prefer a same-repository reusable workflow referenced by relative path
  so the caller and callee use the same commit.
- Prefer official GitHub and Microsoft/Azure actions, then well-maintained actions with clear
  ownership, security posture, release history, and update path. Do not replace a supported action
  with handwritten API or CLI glue without a documented reason.
- Pin every external action and reusable workflow to a full 40-character commit SHA. Add an adjacent
  comment with the reviewed release tag, for example
  `uses: actions/checkout@<commit-sha> # v4.4.0`.
- Before adding or updating an action, verify that the SHA belongs to the documented upstream
  repository and release. Record update ownership in the pull request or dependency automation.
  Mutable tags, branches, forks without provenance, and copied action code are not acceptable.
- Keep reusable workflow inputs and secrets explicit. Avoid `secrets: inherit` when a smaller
  declared interface is practical.

## Commands, data, and failures

- Keep workflows declarative and shell blocks short. Move complex, repeated, or independently
  testable logic into a repository script with its own tests only when supported actions cannot
  satisfy an evidenced requirement. Do not create a custom command host just to wrap native
  validation, what-if, or deployment.
- For Bash, start nontrivial blocks with `set -euo pipefail`, quote expansions, and pass untrusted
  GitHub context values through environment variables instead of interpolating them into scripts.
  For PowerShell, use terminating errors and preserve cancellation and exit codes.
- Never echo credentials, tokens, signed URLs, connection strings, sensitive deployment outputs, or
  transformed secret values. Register generated sensitive values for masking before other output.
- Fail closed. Do not use broad `continue-on-error`, silent fallbacks, or `|| true` around security,
  validation, deployment, or verification gates. Use `if: always()` only for bounded cleanup,
  diagnostics, and summaries that preserve the original failure.
- Validate user inputs against an allowlist before using them in paths, commands, resource names,
  refs, environment names, or deployment scopes.

## Artifacts, caches, and evidence

- Build an immutable artifact once, publish its digest or version, and promote the same bytes through
  environments when releasing application binaries or using an established artifact-promotion
  policy. Do not rebuild a release artifact separately for each environment. Routine Bicep
  deployments may compile from the same commit, pinned toolchain/modules, and unchanged parameter
  inputs; do not add IaC packaging, checksums, or artifact authentication by default.
- Treat downloaded artifacts as untrusted until the producer, run, name, digest, expected files, and
  size are validated. A privileged job must not consume an artifact produced from untrusted code.
- Upload only required files, use `if-no-files-found: error`, choose the shortest operationally
  useful `retention-days`, and never include secrets, credentials, local caches, or raw sensitive
  deployment output.
- Cache only reproducible, non-sensitive dependencies when measured savings justify the added
  complexity. Key caches by lockfile or content hash, prevent untrusted jobs from poisoning caches
  used by privileged jobs, and never cache tokens or deployment state.
- Preserve or add applicable secret scanning, dependency inventory/review, IaC policy scanning, and
  artifact or container vulnerability scanning before privileged consumption or deployment. Make
  security findings blocking according to the repository's risk policy; do not silently downgrade
  an unavailable scanner to success.
- Write concise `$GITHUB_STEP_SUMMARY` evidence for plans, approvals, artifact digests, deployment
  identifiers, and applicable verification results. Reuse action-provided summaries or logs rather
  than creating custom reporting infrastructure. Keep logs and summaries sanitized.

## Conditional Azure deployment rules

These rules apply only to workflows that access or deploy Azure:

- Treat the Microsoft Cloud Security Benchmark (MCSB) as the minimum baseline. Apply DS-1 through
  DS-7 and the applicable governance controls, especially separation of duties, posture management,
  identity, logging, and DevOps ownership. Apply workload-specific controls without translating
  every governance control into custom per-run workflow orchestration.
- Use Infrastructure as Code first. Reuse this repository's Bicep entry points and the
  [`bicep-authoring-validation`](../skills/bicep-authoring-validation/SKILL.md) skill. Do not replace
  declarative infrastructure with Portal steps or a large custom CLI script.
- Authenticate `azure/login` with GitHub OIDC and Microsoft Entra workload identity federation.
  Prefer a user-assigned managed identity or application registration with short-lived tokens. Do
  not add client secrets, publish profiles, storage keys, connection strings, or other long-lived
  credentials when federation or managed identity is supported.
- Grant `id-token: write` only to jobs that call Azure login. Grant least-privilege Azure RBAC at the
  narrowest practical resource scope. Use separate least-privilege preview and deployment identities
  when practical. Preview still needs deployment-operation permissions; use `providerNoRbac` with
  a non-writing preview identity and `provider` to validate deployment-identity permissions.
- Put deployment jobs behind GitHub environments with required reviewers, prevent self-review where
  practical, restrict deployment branches or tags, and scope environment variables and secrets to
  the environment. A production identity must not be available to pull-request jobs.
- Default Bicep deployments to short native Azure CLI steps: compile/lint, provider validation,
  visible `az deployment ... what-if`, protected human approval, then `az deployment ... create`.
  Use a checked-in `.bicepparam` profile and SHA-pinned checkout/OIDC login actions. `az bicep`
  manages and compiles the toolchain; it is not the deployment command. Preserve existing azd
  workflows with `azd provision --preview` rather than introducing a second deployment surface.
- Use the same commit, pinned Bicep version/modules, target scope, and parameter inputs across
  preview and deployment. What-if is a preview, not an executable saved plan or a state lock.
  Force Azure CLI to use its managed pinned Bicep binary rather than a runner PATH binary.
  Validate deployment permissions before create. For delayed approval, changed inputs, suspected
  drift, or a failed apply, inspect state and start a fresh preview/approval flow as appropriate;
  do not blindly retry or treat an unreviewed post-approval preview as renewed approval.
- Surface a concise, sanitized preview for reviewers and require production approval after preview
  but before state changes. Use Azure CLI's standard human-readable what-if step output; the
  operator reviews diagnostics as well as changes. CLI success does not prove complete analysis.
  Do not approve unresolved previews or unreviewed destructive or scope-expanding changes.
  Do not add JSON parsers, hash/equality gates, formatter adapters, or preview test frameworks
  unless an explicit workload requirement calls for them. Ordinary human approval does not.
- Capture non-secret deployment outputs deliberately and pass them through declared job outputs or
  protected artifacts. Never discover "the latest deployment" when a run-specific deployment name
  or output is available.
- Let Azure CLI create wait for and report ARM success or failure. Preserve existing
  workload-specific health checks where applicable, but do not invent a full security audit or
  smoke-test framework for every Bicep change. Provisioning success does not prove application health.
- Do not require rollback/recovery modes, bootstrap environments, last-known-good pointers,
  custom cancellation loops, or recovery artifacts for routine Bicep deployments. Add them only
  for an explicit user requirement or existing workload contract. Report partial deployment state
  on failure and correct the IaC through the normal deployment path; never roll back automatically.
  A job timeout does not stop Azure automatically: inspect the named deployment before retrying.
- Require deployed resources to meet applicable service security baselines and Azure Policy,
  private networking, managed identity, encryption, diagnostic logging, Defender, backup, and
  recovery guidance. Document any exception with owner, scope, risk, compensating control, and
  expiry.
- Prefer GitHub-hosted runners. A self-hosted runner requires a documented private-network need,
  isolation and trust model, ephemeral or clean-job behavior, patching, endpoint protection,
  monitoring, capacity and cost ownership, and a retirement path.

## Required review questions

Before introducing an action, script, runner, identity, or deployment path, record:

| Question | Required conclusion |
|---|---|
| Security | What new trust, credential, permission, network, or supply-chain risk is introduced? |
| Recurring cost | What runner, storage, retention, scanning, and Azure cost persists per run/month? |
| Maintenance | Who owns updates, incidents, patching, and retirement? |
| Review complexity | Can a reviewer understand permissions, inputs, preview, and failure behavior? |
| Reuse | Why is an existing workflow, action, script, or platform capability insufficient? |

## Prohibited patterns

- Long-lived Azure credentials when OIDC is supported.
- Broad subscription roles when a narrower scope or custom least-privilege role is practical.
- `id-token: write` on jobs that do not authenticate to Azure.
- Mutable action tags or branches without immutable provenance controls.
- Privileged execution of fork or pull-request code and artifacts.
- Production deployment without validation, preview, protected approval, and verification.
- Rebuilding equivalent artifacts per environment.
- Opaque inline scripts that duplicate supported actions or tested repository scripts.
- Unbounded jobs, excessive artifact retention, unsafe caches, or undocumented self-hosted runners.

## Source currency and ownership

The repository CODEOWNER owns this instruction and both linked skills. Re-review the sources and
pinned example actions at least quarterly and whenever GitHub Actions, Azure deployment guidance,
MCSB, Azure Well-Architected guidance, or a referenced action has a material release. Last reviewed:
2026-10-08.

- [GitHub secure use reference](https://docs.github.com/en/actions/reference/security/secure-use)
- [GitHub workflow syntax](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax)
- [GitHub deployment environments](https://docs.github.com/en/actions/how-tos/deploy/configure-and-manage-deployments/manage-environments)
- [Deploy to Azure infrastructure with GitHub Actions](https://learn.microsoft.com/devops/deliver/iac-github-actions)
- [Deploy Bicep with Azure CLI](https://learn.microsoft.com/azure/azure-resource-manager/bicep/deploy-cli)
- [Connect GitHub Actions to Azure with OpenID Connect](https://learn.microsoft.com/azure/developer/github/connect-from-azure)
- [MCSB DevOps security](https://learn.microsoft.com/security/benchmark/azure/mcsb-devops-security)
- [MCSB governance and strategy](https://learn.microsoft.com/security/benchmark/azure/mcsb-governance-strategy)
- [Azure Well-Architected Cost Optimization](https://learn.microsoft.com/azure/well-architected/cost-optimization/)
