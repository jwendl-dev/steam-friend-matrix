---
applyTo: "**/*.bicep,**/*.bicepparam"
---

# Bicep Infrastructure as Code Instructions

Follow these durable standards for Bicep templates in this repository. Use the
`/bicep-authoring-validation` skill for procedural discovery, current Azure guidance, authoring,
restore/build/format/lint, deployment validation, cleanup, and failure diagnosis.

## API Versions

- Keep an existing stable API version when it supports the deployed resource and required properties.
  Do not upgrade it merely because a newer stable version exists.
- Upgrade an existing stable API version only when a required capability is unavailable in the
  current version, a relevant security fix requires the change, or Azure corrects the provider
  contract or schema.
- For a newly introduced resource type, use a current stable API version that supports the required
  properties.
- Avoid preview API versions in production code unless a required capability is preview-only.
- Add a concise comment explaining why a preview API version is required.
- Verify every changed API version and property against the current Azure Bicep schema before
  editing the resource declaration.

## Naming

- Use `camelCase` for variable, parameter, output, resource, and module symbolic names.
- Use kebab-case for deployed resource names where Azure naming rules allow it.
- Use short, descriptive names aligned with the resource's responsibility.
- Suffix private endpoint symbolic names with `PrivateEndpoint`.
- Use descriptive kebab-case module file names aligned with the deployed responsibility, such as
  `private-dns.bicep`.

## Private Networking

- Default production PaaS resources to private endpoints and disable public network access where the
  existing architecture requires it.
- Deploy and link the matching private DNS zones for private endpoints.
- Keep each private endpoint's service-specific group ID, private DNS zone, and private DNS zone
  group configuration aligned.
- Preserve the shared Azure Monitor Private Link Scope design and the existing VNet, peering, DNS
  resolver, Bastion, and private runner topology.
- Avoid public IP addresses unless explicitly required and documented.
- Preserve intentional, Entra-authenticated public surfaces documented by the repository rather
  than applying a blanket private-endpoint rule.

## Repository Layout

- Keep the resource-group entry point at `deploy/bicep/main.bicep`.
- Keep environment parameter files at `deploy/bicep/prod.bicepparam` and `deploy/bicep/local.bicepparam`.
- Place reusable modules directly in `deploy/bicep/modules/`, following the existing
  responsibility-based organization.
- Keep runner-specific infrastructure rooted at `deploy/bicep/github-actions-runner.bicep` and its
  existing module.

## Role Assignments

- Never define role assignments inline in `main.bicep` or resource-creation modules.
- Place role assignments in the appropriate dedicated responsibility-specific module:
  `role-assignments.bicep`, `service-bus-role-assignments.bicep`, or
  `managed-grafana-role-assignments.bicep`.
- Use existing resource references to scope assignments to the correct resources.
- Prefer least-privilege built-in roles and the narrowest practical scope.
- Use deterministic role-assignment names and the correct principal type.
- Add explicit module dependencies when resource creation or identity propagation requires ordered
  deployment.

## Service Bus

- Preserve `disableLocalAuth: true`, minimum TLS 1.2, and namespace diagnostic settings.
- Preserve queue, topic, and subscription durability settings, including lock duration, message
  time-to-live, and maximum delivery count, unless the intended behavior is explicitly changing.
- Preserve status-topic duplicate detection and its history window. Because duplicate detection is
  immutable after entity creation, use an explicit replacement entity and cutover path when it must
  change.
- Keep dead-letter-only operator access limited to queue-scoped Azure Service Bus Data Sender and
  Data Receiver assignments in `service-bus-role-assignments.bicep`; do not grant namespace owner
  access solely for dead-letter remediation.

## Parameters, Identity, and Outputs

- Use parameter files for environment-specific values and preserve the distinct local and
  production profiles.
- Mark secret parameters and outputs with `@secure()`.
- Never hardcode credentials, tokens, connection strings, or other secret material.
- Prefer managed identity and Microsoft Entra authentication over local keys.
- Use `existing` resources for references to infrastructure owned outside the current module.
- Use outputs only for required deployment wiring; secure secret-bearing outputs.
- Add comments only for complex logic, required preview APIs, or non-obvious resource intent.

## GitHub Actions Deployment

- Default to Azure CLI: compile/lint, `az deployment ... validate`, visible `what-if`,
  protected human approval, then `az deployment ... create`. Use OIDC login and least privilege.
- Keep workflow YAML declarative and use checked-in `.bicepparam` files, the same source commit,
  pinned Bicep/tool and external module versions, and unchanged target and parameter inputs.
- Use Azure CLI's standard what-if output for operator review, including diagnostics. What-if is
  not a saved plan or state lock. Delayed approval or suspected drift requires a fresh preview and
  approval, not a custom hash gate. Use the managed pinned Bicep binary rather than a PATH binary.
- Do not generate inline deployment frameworks, custom command hosts, rollback/bootstrap modes,
  last-known-good pointers, or IaC artifact promotion unless explicitly required.
- Follow the [Azure deployment skill](../skills/azure-github-actions-deployment/SKILL.md) for the
  workflow and failure-handling procedure. Keep infrastructure declarations in Bicep, not shell.

## Monitoring

- Preserve the shared Log Analytics workspace and workspace-based Application Insights design,
  authenticated ingestion, and private ingestion and query access.
- Preserve diagnostic settings, workbooks, and alerts when changing monitored resources or their
  telemetry dependencies.
- Keep both the Log Analytics workspace and Application Insights registered as scoped resources in
  the shared Azure Monitor Private Link Scope.
- Keep monitoring resources and Managed Grafana role assignments in their existing separate modules.
- Keep connection-string outputs secure and store runtime secret material in Key Vault rather than
  source or deployment metadata.
