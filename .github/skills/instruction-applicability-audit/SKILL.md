---
name: instruction-applicability-audit
description: Audit repository Copilot instructions and skills against current source, dependencies, workflows, and deployment evidence. Use when asked to review instruction applicability, remove unsupported technology guidance, prevent instruction drift, or decide whether procedural guidance belongs in an opt-in skill.
---

# Instruction Applicability Audit

Audit `.github/instructions/` and `.github/skills/` against the repository as it exists now. Treat
source files, project manifests, package references, workflows, deployment files, and active
configuration as evidence; do not infer technology adoption from an instruction or historical
document alone.

## Safety and scope

- Start with read-only inspection.
- Do not install packages, scaffold projects, or modify application code to make an instruction
  appear applicable.
- Do not retain generic boilerplate merely because it may be useful someday.
- Preserve unrelated user changes and coordinate with open issues that own overlapping instruction
  or skill work.
- Never include secrets, tenant identifiers, repository contents, privileged CELA material, or
  customer data in the audit report or examples.

## Build the evidence matrix

For every instruction or skill under review, record:

| Field | Required evidence |
|---|---|
| Guidance | File and the technology, convention, or workflow it prescribes |
| Activation | `applyTo` glob for instructions; `description` triggers for skills |
| Source evidence | Matching source files, symbols, project types, and composition roots |
| Dependency evidence | Relevant package, SDK, tool, or module declarations |
| Operational evidence | Workflows, deployment resources, configuration, and current runbooks |
| Disposition | Keep, narrow, move procedural content to a skill, or delete |
| Follow-up | Cross-references, indexes, tests, or related issues that must change |

Use targeted searches rather than broad assumptions. At minimum:

1. Inventory `.github/instructions/*.instructions.md` and `.github/skills/*/SKILL.md`.
2. Read solution/project manifests and package references.
3. Search source by both file patterns and technology-specific symbols.
4. Inspect workflows, deployment files, and active configuration for operational technologies.
5. Search the repository for references to every file proposed for removal or rename.
6. Check related GitHub issues before changing content owned by another task.

## Choose the disposition

- **Keep** an instruction only when it is a concise, permanent rule for technology or files present
  in the repository.
- **Narrow** an instruction when its glob captures unrelated active files or its rules exceed the
  proven technology scope.
- **Move to a skill** only when the content is a reusable, project-plausible procedure with explicit
  triggers, prerequisites, evidence, validation, and failure reporting.
- **Delete** unsupported, speculative, duplicated, obsolete, or generic boilerplate.

Do not convert unsupported technology setup guidance into a skill solely to avoid deleting it.

## Apply changes coherently

When changing the catalog:

1. Remove or narrow the automatic instruction.
2. Remove the same unsupported assumptions from retained instructions.
3. Update `.github/instructions/README.md` and `.github/skills/README.md` as applicable.
4. Update all direct cross-references and examples.
5. Keep static coding standards in instructions; keep request-specific workflows in skills.

## Validate

Before reporting completion:

1. Search for stale references to removed or renamed files.
2. Confirm every cataloged instruction and skill exists.
3. Confirm every tracked instruction and skill appears in its catalog.
4. Re-run technology searches and explain any remaining match that could look like contradictory
   evidence.
5. Run existing repository checks that cover the changed file types. Do not add a new validator
   merely to make the audit pass.
6. Review the diff for unrelated changes and overlap with linked issues.

## Report failures

If evidence is ambiguous, do not silently keep or delete guidance. Report the exact conflicting
files, symbols, packages, or issue ownership; state which disposition is blocked; and identify the
smallest follow-up needed to resolve it.
