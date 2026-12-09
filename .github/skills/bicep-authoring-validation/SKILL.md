---
name: bicep-authoring-validation
description: Author, change, review, format, lint, compile, or diagnose Azure Bicep infrastructure in this repository. Use for deploy/bicep/main.bicep, deploy/bicep/modules, .bicepparam files, private networking, identity and RBAC, Service Bus, monitoring, or VM infrastructure.
---

# Bicep Authoring and Validation

Use this workflow for repository Bicep work. Keep discovery and local validation read-only until the requested change and its affected deployment surfaces are understood. Do not deploy infrastructure merely to validate an authoring change.

## 1. Discover the change surface

1. Read the applicable Bicep instructions in `.github/instructions/bicep.instructions.md`.
2. Inspect the working tree before editing. Preserve unrelated changes and do not remove generated or untracked files unless this workflow created them.
3. Start from the repository's actual deployment layout:
   - `deploy/bicep/main.bicep` is the resource-group entry point.
   - `deploy/bicep/modules/` contains reusable resource modules.
   - `deploy/bicep/local.bicepparam` is the small local validation profile.
   - `deploy/bicep/prod.bicepparam` is the production profile consumed by `.github/workflows/deploy-vm-infrastructure.yaml`.
   - `deploy/bicep/github-actions-runner.bicep` is the private runner entry point.
4. Trace every changed module to its callers, parameters, outputs, parameter profiles, scripts, and workflows. When available, use Bicep's `get_file_references` capability; otherwise search repository references directly.
5. Update an existing file in place. Put a new reusable module directly in `deploy/bicep/modules/` and wire it through the appropriate existing entry point. Only create another output path when the user explicitly requests it; do not invent a new infrastructure root.

For Bicep CI or deployment workflow changes, also follow the
[`github-actions-authoring-validation`](../github-actions-authoring-validation/SKILL.md) skill.
Prefer native GitHub Actions path filters over shell-based changed-file detection, and account for
the pending-check behavior before making a path-filtered workflow required.

## 2. Verify current Azure guidance

Before introducing a resource type, materially changing its properties, or changing its API version:

1. Obtain current Azure code-generation best practices through the available Azure best-practices tool.
2. Prefer the official Bicep MCP capabilities when the host exposes them:
   - `get_bicep_best_practices`
   - `get_az_resource_type_schema`
   - `list_az_resource_types_for_provider`
   - `list_avm_metadata`
   - `get_bicep_file_diagnostics`
   - `get_file_references`
   - `format_bicep_file`
3. Tool names can be routed differently between Copilot hosts. Discover the available Azure or Bicep tool capabilities instead of inventing a wrapper name. If no equivalent tool is available, use official Microsoft Learn Bicep schema and CLI documentation and the [Azure Verified Modules index](https://aka.ms/AVM).
4. Apply the authoritative [API-version policy](../../instructions/bicep.instructions.md#api-versions) before editing the resource declaration.
5. Verify every changed API version and property against the selected schema.
6. If adding or changing an AVM reference, verify the module name, current version, required inputs, outputs, and compatibility before editing. Do not replace a repository resource module with AVM without a task-specific reason.

## 3. Author the smallest coherent change

Follow existing names, types, loops, conditions, and module boundaries. Keep environment-specific values in parameter files and preserve the distinction between local and production profiles.

For resource naming, follow the explicit application/suffix convention in the Bicep instruction:
never introduce `uniqueString` for resource names. Inspect every changed template and module for
generated resource-name hashes, validate provider-specific name lengths and characters, and use
explicit `.bicepparam` values to resolve global name collisions. Treat a resource-name change as a
new-resource/migration operation, not an in-place rename; document data preservation and recovery
before deployment.

Use the authoritative guidance for each affected surface instead of restating its architecture in this
workflow:

| Change surface | Authoritative guidance | Authoring checkpoint |
|---|---|---|
| Naming, private networking, role assignments, identity, parameters, secrets, and outputs | Bicep instruction sections for [naming](../../instructions/bicep.instructions.md#naming), [private networking](../../instructions/bicep.instructions.md#private-networking), [role assignments](../../instructions/bicep.instructions.md#role-assignments), and [parameters, identity, and outputs](../../instructions/bicep.instructions.md#parameters-identity-and-outputs) | Confirm the change follows every applicable durable rule before validation. |
| VM network topology, sizing, security, activity state, and production parameters | [Network topology](../../../docs/architecture/vm-deployment.md#network-topology), [VM configuration](../../../docs/architecture/vm-deployment.md#virtual-machine-configuration), [security](../../../docs/architecture/vm-deployment.md#security), and [parameter configuration](../../../docs/architecture/vm-deployment.md#parameter-configuration) | Compare the changed behavior with the documented production architecture and update that document when the intended architecture changes. |
| Service Bus namespace, entity, topology, or migration-stage changes | [Service Bus Bicep instructions](../../instructions/bicep.instructions.md#service-bus) and [Service Bus deployment stages](../../../docs/architecture/service-bus-premium-hybrid-migration-guide.md#deployment-stages) | Preserve the namespace and entity invariants, identify the current and intended stage, and do not advance the production stage during routine authoring. Set `entities-synced` only after Azure entity sync completes, and do not run migration lifecycle operations as part of Bicep authoring. |
| Azure Monitor, Application Insights, AMPLS, Grafana, or alerts | Bicep instructions for [monitoring](../../instructions/bicep.instructions.md#monitoring), plus [Application Insights authentication and canary validation](../../../docs/architecture/vm-deployment.md#application-insights-authentication-and-canary-validation), [Managed Grafana mechanism](../../../docs/architecture/managed-grafana-private-link.md#mechanism), and [alert deployment and validation](../../../docs/architecture/migration-platform-alerting.md#deployment-and-validation) | Preserve every applicable durable monitoring rule, then select the verification path for each affected telemetry, query, dashboard, or alert surface. |
| Private deployment runner | [VMSS security and operations](../../../docs/architecture/private-github-actions-runner.md#vmss-security-and-operations) | Trace runner entry-point, module, identity, network, and workflow effects together. |

When a parameter or user-defined type changes, update and compile both parameter profiles. Use
synthetic placeholders in examples and diagnostics rather than environment-specific identifiers or
secret material.

## 4. Validate in stages

Use `az bicep` because it is the repository's established CLI surface. Run commands from the repository root. Capture exact failures and stop at the smallest failing stage.

Keep the validation stages distinct even though their diagnostics overlap:

- `az bicep build` proves that a Bicep file compiles and emits an ARM template. It covers syntax,
  type, schema, and module-reference validation, and it also reports analyzer diagnostics encountered
  during compilation.
- `az bicep lint` is the explicit analyzer-focused stage. It reports source diagnostics without
  emitting an ARM template. Keep this stage even when `build` reported no analyzer findings.
- `az bicep build-params` proves that each parameter profile compiles against its referenced entry
  point and that its parameter bindings are valid.

### Targeted local checks

For each changed leaf module:

```powershell
az bicep restore --file deploy/bicep/modules/<module>.bicep
az bicep build --file deploy/bicep/modules/<module>.bicep --stdout | Out-Null
az bicep lint --file deploy/bicep/modules/<module>.bicep
```

Check formatting only for changed files by writing canonical output to a temporary file and comparing it with the source:

```powershell
$source = 'deploy/bicep/modules/<module>.bicep'
$formatted = Join-Path ([IO.Path]::GetTempPath()) "$([IO.Path]::GetRandomFileName()).bicep"
try {
	az bicep format --file $source --outfile $formatted --indent-kind Tab --newline-kind CRLF --insert-final-newline
	if ($LASTEXITCODE -ne 0) { throw "Failed to format $source." }
	if ((Get-FileHash $source).Hash -ne (Get-FileHash $formatted).Hash) {
		throw "$source is not canonically formatted."
	}
}
finally {
	Remove-Item $formatted -ErrorAction SilentlyContinue
}
```

Do not silently rewrite unrelated Bicep files. If formatting is needed, format only the changed files
with `--indent-kind Tab`, inspect the resulting diff, and verify that indentation remains tabs before
applying the formatter output. Discard formatter output that converts indentation to spaces.

Then validate entry-point wiring and both environments:

```powershell
az bicep restore --file deploy/bicep/main.bicep
az bicep build --file deploy/bicep/main.bicep --stdout | Out-Null
az bicep lint --file deploy/bicep/main.bicep
az bicep build-params --file deploy/bicep/local.bicepparam --stdout | Out-Null
az bicep build-params --file deploy/bicep/prod.bicepparam --stdout | Out-Null
```

Both checked-in parameter profiles read `VM_PASSWORD` from the process environment. If it is absent, set a non-secret, process-only validation placeholder before `build-params`; do not persist or print it, and remove it after validation. Treat compiler and analyzer warnings as actionable. If the Bicep MCP diagnostics capability is available, use it to supplement rather than replace the repository CLI checks.

Compile `deploy/bicep/github-actions-runner.bicep` when changing its entry point, module, network outputs, or workflow:

```powershell
az bicep build --file deploy/bicep/github-actions-runner.bicep --stdout | Out-Null
az bicep lint --file deploy/bicep/github-actions-runner.bicep
```

### Optional authenticated Azure checks

Run provider validation or what-if only when the user requests it or the task requires Azure-semantic verification and the current environment already has the necessary login, resource group, deployment identity, policy access, and secret inputs.

Mirror `.github/workflows/deploy-vm-infrastructure.yaml`: use the appropriate checked-in parameter profile, inject `adminPassword` without printing it, resolve `deploymentIdentityPrincipalId`, specify `--validation-level Provider`, use a unique deployment name, and report sanitized policy-denial operations on failure.

Use `az deployment group validate` before `az deployment group what-if`. Do not run `az deployment group create` as validation.

## 5. Diagnose failures precisely

1. Record the exact command, exit code, affected file and line, diagnostic code, and relevant sanitized stderr.
2. Classify the failure:
   - Bicep syntax, type, API schema, module reference, or analyzer diagnostic
   - missing or incompatible local CLI/tooling
   - missing Azure authentication, secret input, identity, or resource-group prerequisite
   - Azure provider, regional capacity, RBAC, policy, or deployment-state failure
3. Correlate diagnostics by source file, source location, and diagnostic code. When `build` and `lint`
   report the same finding, report the earliest stage as the first failing stage and treat the later
   occurrence as confirmation, not as a separate failure.
4. Do not hide a source diagnostic behind a success-shaped fallback or misclassify it as an Azure login failure.
5. Make a focused correction and rerun the smallest failed command before rerunning entry-point and parameter validation.
6. If blocked, report what passed, the first failing command, sanitized evidence, whether the failure predates the change, and the exact prerequisite or owner needed.

## 6. Clean up and report

- Remove ARM JSON, temporary parameter files, snapshots, diagnostic fixtures, and other artifacts created by validation.
- Do not remove pre-existing files or caches.
- Inspect the final diff for dead parameters, variables, types, and outputs; hardcoded environment values; accidental production-stage changes; and unrelated formatting.
- Report changed infrastructure surfaces, commands run, warnings or conditional checks not run, and any deployment or operator follow-up. Never report secret values.
