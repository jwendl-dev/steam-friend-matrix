# Project Agent Skills

Project agent skills are task-oriented workflows that GitHub Copilot loads only when their
descriptions match the current request. They complement the repository's always-on and
path-specific [custom instructions](../instructions/README.md).

## Catalog

| Skill | Use for |
|---|---|
| [`bicep-authoring-validation`](bicep-authoring-validation/SKILL.md) | Authoring, modifying, validating, or reviewing the repository's Bicep infrastructure |
| [`code-review`](code-review/SKILL.md) | Reviewing changes across the .NET solution, migration worker and CLIs, Azure infrastructure, tests, and Migration Control extension |
| [`dotnet-quality-gate`](dotnet-quality-gate/SKILL.md) | Validating formatting, NuGet vulnerabilities, builds, and tests for C# source, .NET project or solution files, or an applicable `.editorconfig` before completion or pull-request publication |
| [`eraser-diagram-authoring`](eraser-diagram-authoring/SKILL.md) | Creating, updating, exporting, or integrating repository Eraser diagrams, including migration from inline diagram syntax |
| [`github-actions-authoring-validation`](github-actions-authoring-validation/SKILL.md) | Creating, changing, reviewing, or validating GitHub Actions workflows and their trust, provenance, and actionlint contracts |
| [`azure-github-actions-deployment`](azure-github-actions-deployment/SKILL.md) | Validating Bicep, displaying Azure CLI what-if for human review, obtaining protected approval, and deploying with Azure CLI and OIDC |
| [`instruction-applicability-audit`](instruction-applicability-audit/SKILL.md) | Auditing Copilot instructions and skills against current source, dependencies, workflows, and deployment evidence |
| [`migration-troubleshooting`](migration-troubleshooting/SKILL.md) | Diagnosing failed, stalled, dark, or inconsistent migrations across the end-to-end control and data path |
| [`migration-operations`](migration-operations/SKILL.md) | Planning, executing, resuming, validating, or escalating Perforce-to-Git migration stages |
| [`powershell-authoring-validation`](powershell-authoring-validation/SKILL.md) | Selecting, authoring, reviewing, testing, and validating PowerShell as a last-resort Windows automation surface |

## Skills versus instructions

Put guidance in `.github/instructions/` when it is a concise coding or repository rule that applies
to every task or every file matching an `applyTo` pattern. Examples include C# async standards,
test conventions, documentation placement, and Bicep security requirements.

Put guidance in `.github/skills/` when it is a detailed workflow for a recognizable task and should
be loaded only when that task is relevant. Skills may coordinate evidence from several components,
reference commands and runbooks, define safe operating boundaries, and prescribe an output shape.

Do not copy static standards into a skill. Link to the applicable instruction file. Do not copy an
operational runbook into a skill. Link to the authoritative runbook and describe how Copilot should
select and apply it.

Do not create a skill merely to preserve generic, unsupported, or speculative instruction content.
When dependencies, project types, workflows, or deployment topology change, invoke
[`instruction-applicability-audit`](instruction-applicability-audit/SKILL.md) to reconcile the
catalog with current repository evidence.

## Authoring convention

Each skill lives at `.github/skills/<skill-name>/SKILL.md`.

- Use a lowercase, hyphenated directory name.
- Name the file exactly `SKILL.md`.
- Include YAML frontmatter with a unique `name` matching the directory and a `description` that
  states both what the skill does and when Copilot should use it.
- Keep activation language specific enough that unrelated tasks do not load the skill.
- Prefer repository-relative links to current source documentation over duplicated commands.
- Omit `allowed-tools` unless maintainers have reviewed and intentionally pre-approved every
  capability. The project skills currently pre-approve no shell or script execution.
- Keep examples synthetic. Never include secrets, tenant identifiers, real queue payloads,
  repository contents, customer data, privileged CELA content, or unredacted depot details.

Every operational skill must define:

1. prerequisites and scope;
2. a read-only evidence phase before any mutation;
3. the minimum evidence needed to support a conclusion;
4. explicit confirmation boundaries for destructive or externally visible actions;
5. validation after an action;
6. sanitized failure reporting and stop/escalation conditions; and
7. links to the authoritative commands, state contracts, and runbooks.

## References

- [GitHub Docs: Adding agent skills for GitHub Copilot](https://docs.github.com/en/copilot/how-tos/copilot-on-github/customize-copilot/customize-cloud-agent/add-skills)
- [Agent Skills specification](https://agentskills.io/specification)
- [Repository instruction catalog](../instructions/README.md)
- [System architecture index](../../docs/architecture/README.md)
- [Migration CLI reference](../../src/CodeCleanupTool.MigrationCli/README.md)
- [Orchestration CLI reference](../../src/CodeCleanupTool.OrchestrationCli/README.md)
- [Worker reference](../../src/CodeCleanupTool.Worker/README.md)
