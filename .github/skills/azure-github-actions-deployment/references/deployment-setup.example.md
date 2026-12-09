# Reference Bicep Deployment Setup

The [reference workflow](secure-bicep-deployment.example.yaml) is illustrative, not an active
workflow in this repository. Copy and adapt it only when requested.

## Prerequisites

- An existing resource group and a checked-in `deploy/bicep/prod.bicepparam` whose `using`
  declaration references the intended Bicep entry point.
- Azure CLI `2.76.0` or later on each runner for `--validation-level`, and the pinned Bicep
  version. Set `bicep.use_binary_from_path=false` before installing the managed binary.
- Repository variables `AZURE_TENANT_ID`, `AZURE_SUBSCRIPTION_ID`, and `AZURE_RESOURCE_GROUP`.
  Do not shadow these target variables in the environments.
- GitHub environments `preview` and `production`, each restricted to the exact `main` branch.
  Production requires deployment reviewers; prevent self-review when practical.
- An environment-scoped `AZURE_CLIENT_ID` for each identity, with OIDC federation bound to its
  respective environment. The production identity must not federate to pull-request subjects.
- Preview RBAC sufficient for validation and what-if with `ProviderNoRbac`; deployment RBAC
  sufficient for provider validation and create at the intended scope. Reader alone may not grant
  the deployment-operation permissions required by preview.

Adjust the branch condition and both environment branch restrictions together if the trusted branch
is not `main`. Repository settings enforce the boundary even if someone edits workflow YAML.

Use parameter profiles containing non-secret values and versioned Key Vault references where
applicable. If the profile reads environment variables, supply the same values to every CLI step in
both jobs; do not silently substitute validation placeholders in a deployment. Never log secret
values. Review resource properties that what-if may display, not just parameter annotations.
Declare secret outputs as secure. The example suppresses validate/create JSON output; capture only
explicitly required non-secret outputs if the workload needs them.

The example pins checkout, OIDC login, and the Bicep version. Pin external Bicep modules too.
The CODEOWNER owns these updates; dependency automation may propose reviewed pin changes.

## Normal operation

Dispatch from `main`. The preview job compiles the profile, runs provider validation, and displays
the CLI's normal human-readable what-if output. Review changes and diagnostics before approving the
production environment. Incomplete or unsupported analysis is a reason to withhold approval even
when the CLI exits successfully. Both jobs check out the dispatched commit and use the same target
and parameter profile; no IaC artifact packaging is required.

The dependent deployment job waits for protected-environment approval, validates permissions with
the deployment identity, then uses `az deployment group create`. GitHub environment approval is the
operator's authorization to proceed; an interactive CLI confirmation prompt is not suitable for a
headless runner. Use `create --confirm-with-what-if` only in an attended CLI session, not as a
substitute for the protected job.

What-if is not a saved plan and does not lock Azure state. This example does not compare hashes,
parse preview JSON, invoke internal formatter APIs, or perform another unreviewed preview after
approval. If approval is delayed or drift is suspected, cancel the pending apply and start a fresh
run for renewed review. Input changes likewise need a new preview and approval. Strict automated
change-policy enforcement is a separate, explicit workload requirement, not provided by this
minimal operator-controlled flow.

The create command waits for the ARM deployment result and fails the job on deployment failure.
Keep an existing health check when the workload needs it; provisioning success alone does not
prove application health.

## Failure handling

Inspect the named deployment and its failed operations. Correct the Bicep or configuration and
start a new run through the same validation, preview, and approval path. A failed deployment may
leave partial changes, and a timed-out GitHub job may leave Azure still deploying; confirm provider
state before starting another deployment.

Do not simply rerun a failed deployment job with the old preview; inspect partial state and obtain
a fresh preview and approval. There is no automatic rollback, recovery pointer, or bootstrap mode.
Never redeploy older infrastructure blindly or treat Bicep as a transactional rollback mechanism.
