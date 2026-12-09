---
name: azure-github-actions-deployment
description: Author, review, validate, preview, or execute Azure deployments from GitHub Actions. Use for Azure OIDC, protected deployment environments, Bicep or ARM validation and what-if, deployment actions, Azure RBAC, or deployment outputs.
---

# Azure GitHub Actions Deployment

Default to **compile/lint, validate, display what-if, obtain human approval, then deploy with
Azure CLI**. Use checked-in Bicep parameter files and native GitHub environment protection rather
than generating a custom deployment framework.

Apply [`github-actions.instructions.md`](../../instructions/github-actions.instructions.md) and
compose with [`github-actions-authoring-validation`](../github-actions-authoring-validation/SKILL.md).
For Bicep source changes, use
[`bicep-authoring-validation`](../bicep-authoring-validation/SKILL.md) for schema checks,
formatting, linting, and compilation.

The [reference workflow](references/secure-bicep-deployment.example.yaml) uses SHA-pinned checkout
and OIDC login actions plus short Azure CLI steps. Adapt its paths, scope, environments, identities,
and timeouts to the workload; it is not an active deployment workflow.

## 1. Discover the existing deployment

1. Inspect the working tree, workflows, Bicep entry points, parameter profiles, and existing checks.
2. Obtain current Azure best practices and relevant Microsoft Learn deployment guidance.
3. Identify the target scope, trusted branch, deployment environment, identity permissions, and
   any private-network runner requirement.
4. Reuse existing automation. Add a script or dependency only for an evidenced requirement that
   supported actions or a few direct CLI commands cannot satisfy.

Keep discovery read-only. Do not log in to Azure, change repository settings, or deploy merely to
validate workflow authoring.

## 2. Keep authentication and protection explicit

- Use `azure/login` with GitHub OIDC, not stored client secrets or publish profiles.
- Grant `contents: read` for checkout and `id-token: write` only to jobs that log in.
- Scope Azure RBAC to the narrowest practical deployment scope. Validation and what-if need their
  own deployment-operation permissions; a generic Reader role is not necessarily sufficient.
- Use a separate least-privilege preview identity when practical. With a preview identity that
  cannot write resources, use `--validation-level ProviderNoRbac`; use `Provider` to check deployment
  permissions with the deployment identity. Template-only validation is not provider validation.
- Keep production credentials unavailable to pull-request jobs. Untrusted PRs get local
  compile/lint checks, not privileged Azure execution.
- Restrict every credential-bearing environment to the trusted deployment branch. Configure
  production reviewers outside workflow source; a YAML branch condition is defense in depth.
- Prefer GitHub-hosted runners unless private network access requires the existing private runner.
- Use non-canceling deployment concurrency and bounded job timeouts.

Do not create identities, RBAC assignments, federated credentials, environment protections, or
network exceptions implicitly.

## 3. Validate, preview, and deploy

Use Azure CLI's native deployment commands. `az bicep` manages and compiles Bicep; the command
that deploys it at resource-group scope is **`az deployment group create`**, not `az bicep deploy`.

1. Compile and lint locally without Azure credentials through the Bicep authoring skill. Compile
   the checked-in `.bicepparam` profile too; local compilation is not provider validation.
2. In a trusted preview job, log in with OIDC and run `az deployment group validate` with the
   intended scope and parameter profile. Require the command to succeed.
3. Run `az deployment group what-if` with the same inputs. Leave the CLI's normal human-readable
   output in the Actions step log; do not use `--no-pretty-print` or rebuild the formatter.
4. An operator reviews the preview and diagnostics, then approves the dependent apply job through
   a protected GitHub environment. Approval is a human decision, not a hash comparison or a
   successful validation exit code.
5. After approval, use the deployment identity to validate with `Provider`, then run
   `az deployment group create`. Let the CLI wait for the ARM result and propagate failure.

Require Azure CLI `2.76.0` or later for validation levels. In each runner job, configure
`az config set bicep.use_binary_from_path=false` before
`az bicep install --version "v$BICEP_VERSION"` so a hosted runner's PATH binary cannot override the
pinned managed compiler. Use the same Bicep version in compile, preview, and apply.

Use `.bicepparam` for environment values; its `using` declaration selects the template. Set the
same explicit Bicep version, parameter profile, target subscription, and scope in all operations.
Use version-pinned external modules and stable input values. Do not let a parameter profile read
different environment values or mutable external data between preview and deployment.

For approval after preview, use a preview job and a dependent deployment job with a protected
production environment. Check out `${{ github.sha }}` in both jobs, not the current branch tip.
Keep target configuration shared and give both identities access to the same parameter values and
Key Vault secret versions where applicable. The reference uses repository variables for the target
and environment variables for the distinct identity client IDs.

What-if is an advisory preview, **not an executable saved plan or a state lock**. Review deletes,
replacements, RBAC, public exposure, scope changes, and incomplete-analysis diagnostics explicitly.
A successful what-if exit code does not guarantee that ARM predicted every change. Do not approve
an unresolved or unsupported preview; investigate it and obtain usable evidence first.

The normal flow is one visible preview followed by approval and apply. Do not add an unreviewed
post-approval what-if as if it renews approval, or require automatic preview equality. If approval
is delayed, inputs change, or drift is suspected, cancel the pending apply and start a fresh run
for a new preview and approval. Do not blindly retry a failed apply; inspect partial Azure state.
This operator-controlled flow accepts that Azure state can change between preview and create.
Preserve an existing explicit policy gate when the workload requires one; do not invent one from
the general advice to review drift.

Use the CLI's standard what-if output as evidence. Ensure resource properties are safe to log;
secure parameters do not make every resource property confidential. Formatting is not redaction.
Never publish sensitive results or unfiltered deployment outputs.

The resource-group command sequence is:

```powershell
az deployment group validate <target-and-inputs> --validation-level ProviderNoRbac
az deployment group what-if <same-target-and-inputs> --validation-level ProviderNoRbac
# Human reviews the preceding output and approves the protected apply job.
az deployment group validate <same-target-and-inputs> --validation-level Provider
az deployment group create <same-target-and-inputs>
```

Use the corresponding CLI `sub`, `mg`, or `tenant` deployment command group for other scopes.
For existing azd workflows, use `azd provision --preview` before provision rather than adding a
second deployment surface.

## 4. Keep additional orchestration opt-in

Do not introduce these for a routine Bicep deployment unless the user requests them or an existing
workload contract requires them:

- rollback, recovery, or bootstrap modes and last-known-good pointers;
- custom .NET, Python, Bash, or PowerShell deployment command hosts;
- what-if JSON parsers, digest/equality gates, formatter adapters, or their bespoke test harnesses;
- checksum manifests, artifact authentication protocols, or compiled IaC promotion jobs;
- custom cancellation/polling loops or automatic retry/redeployment;
- blanket post-deployment security audits or invented smoke-test infrastructure.

Application release binaries still use build-once artifact promotion. Bicep source can be compiled
from the same commit with the same pinned toolchain and inputs; it does not require packaging by
default. Respect any existing artifact-promotion policy without expanding it into a recovery system.

Bicep deployment is not transactional rollback. On failure, report the deployment name and provider
diagnostics, inspect partial state, and correct the IaC through the normal flow. Do not automatically
redeploy older templates or delete resources. A job timeout does not prove Azure stopped deploying;
check the named deployment's state before another state-changing attempt.

## 5. Confirm, validate, and report

- Before executing a state-changing deployment, confirm the exact scope, commit, parameter profile,
  identity, and proposed changes unless the user already requested that exact deployment.
- Validate workflow syntax, action inputs, pinned upstream commits, and trust boundaries through
  the GitHub Actions authoring skill. Validate changed Bicep through the Bicep authoring skill.
- Let `az deployment ... create` wait for the ARM result and propagate failure. Do not use
  `--no-wait`, background deployment, or redundant polling in the normal flow. Capture only
  allowlisted non-secret outputs when required, using the named deployment rather than "latest".
- Retain existing workload-specific health checks when deployment changes require them. ARM success
  proves provisioning, not application health; do not claim checks that did not run.
- Report commit, target, deployment name, and outcome without secret outputs. For failure, include
  the failing stage, sanitized provider diagnostics, whether partial changes are possible, and the
  next prerequisite. Do not broaden RBAC, bypass approval, or enable public access to get a green run.

## Sources and ownership

Last reviewed: 2026-10-08. The repository CODEOWNER owns action-pin updates and should re-review
this skill and the linked instructions quarterly and after material upstream changes.

- [Deploy Bicep with Azure CLI](https://learn.microsoft.com/azure/azure-resource-manager/bicep/deploy-cli)
- [Deploy to Azure infrastructure with GitHub Actions](https://learn.microsoft.com/devops/deliver/iac-github-actions)
- [Bicep what-if limitations](https://learn.microsoft.com/azure/azure-resource-manager/bicep/deploy-what-if)
- [Connect GitHub Actions to Azure with OpenID Connect](https://learn.microsoft.com/azure/developer/github/connect-from-azure)
- [GitHub deployment environments](https://docs.github.com/en/actions/how-tos/deploy/configure-and-manage-deployments/manage-environments)
