---
applyTo: "**/*.md"
---

# Documentation Instructions

Follow these conventions for creating and organizing documentation in this repository.

## Documentation Organization

All documentation should be placed in the `docs/` directory and organized by the supported
top-level categories below. The table in [`docs/README.md`](../../docs/README.md) is the
authoritative category index; keep this guidance synchronized with it whenever the taxonomy
changes.

### Documentation Categories

| Category | Location | Use for | Examples |
|----------|----------|---------|----------|
| **Architecture** | `docs/architecture/` | Technical architecture, deployment, infrastructure, and system setup guides | `vm-deployment.md`, `github-oidc-vm-deployment-setup.md` |
| **Diagrams** | `docs/diagrams/` | Eraser.io diagram sources and exported PNGs | `automation-architecture.eraserdiagram`, `automation-architecture.png` |
| **Issues** | `docs/issues/` | Cross-cutting issue histories and lessons learned that span multiple fixes or migrations | `p4-to-git.md` |
| **Prompts** | `docs/prompts/` | Canonical, reusable prompts that are part of project operation | `copilot-diagnostics-prompt.md` |
| **Reference** | `docs/reference/` | Stable operational lookup material, prerequisites, identifiers, and style guidance | `tools-and-prereqs.md`, `voice-cheat-sheet.md` |
| **Research** | `docs/research/` | Investigations, experiments, analysis, and historical research artifacts | `training-data-extraction-risks.md`, `004-copilot-to-scan-code/` |
| **Steps** | `docs/steps/` | Task-oriented, step-by-step execution guides and manual runbooks | `step-by-step-guide.md`, `repo-init-manual-runbook.md` |
| **User Guides** | `docs/user/` | End-user product guides, command references, and packaged documentation | `README.md`, `repository-commands.md` |

### Supported Top-Level Categories

- Use only the top-level categories in the table above.
- Category-specific nested folders are allowed when they improve navigation or preserve an
  established structure, such as `docs/cela/archive/` and numbered research subprojects.
- Before adding, renaming, or removing a top-level category, update `docs/README.md` and this file
  in the same change.
- Do not move correctly categorized existing documentation merely to reduce the number of
  top-level folders.

## Naming Conventions

- Use **kebab-case.md** for all documentation files (e.g., `github-oidc-setup.md`, `us-21-implementation-summary.md`)
- **Exception**: Standard GitHub files at the repository root keep their conventional names: `README.md`, `CONTRIBUTING.md`, `CHANGELOG.md`, `LICENSE.md`, `CODE_OF_CONDUCT.md`
- `README.md` keeps its conventional name when used for `docs/`, category, or subproject indexes
- Include descriptive prefixes/suffixes for clarity:
  - `issue-####-` for documentation tied to a GitHub issue, task, or fix
  - `us-####-` for documentation tied to a user story
  - `*-fix.md` for problem/solution documentation
  - `*-summary.md` for work summaries
  - `*-guide.md` for step-by-step guides
  - `*-setup.md` for configuration guides
- Use the actual issue or user-story number in place of `####`. Choose the prefix from the work-item type; do not use `us-` for issue-only work or `issue-` for a user story.

## Diagrams in Documentation

**Never embed inline diagram syntax in markdown files.** This includes Mermaid (` ```mermaid `), PlantUML, ASCII art, and any other inline diagram-as-code format.

All diagrams must use the Eraser.io workflow:

1. Create a `.eraserdiagram` source file in `docs/diagrams/`
2. Generate a `.png` export via the Eraser MCP server (dark theme, solid background)
3. Reference both files in the markdown:

```markdown
![Diagram Name](../diagrams/diagram-name.png)

> Source: [diagram-name.eraserdiagram](../diagrams/diagram-name.eraserdiagram)
```

If you encounter an existing Mermaid block in a `.md` file, **migrate it** to an `.eraserdiagram` source file and replace the fenced code block with the standard PNG + source reference pattern above.

See `.github/instructions/diagrams.instructions.md` for diagram policy and
`.github/skills/eraser-diagram-authoring/SKILL.md` for the authoring, export, and migration
workflow.

## When Creating New Documentation

### Determine the correct folder:
- **Technical architecture, deployment, infrastructure, or system setup?** → `docs/architecture/`
- **Diagram source or image?** → `docs/diagrams/`
- **Cross-cutting issue history or lessons learned?** → `docs/issues/`
- **Canonical reusable operational prompt?** → `docs/prompts/`
- **Stable lookup, prerequisite, identifier, or style guidance?** → `docs/reference/`
- **Investigation or research topic?** → `docs/research/`
- **End-user product guide or command reference?** → `docs/user/`

### Use descriptive kebab-case names:
- `docs/architecture/github-oidc-vm-deployment-setup.md` - Infrastructure setup guide
- `docs/playbooks/worker-rollout.md` - Recurring operational procedure
- `docs/steps/repo-init-manual-runbook.md` - Manual execution guide
- `docs/research/eraser-mcp-investigation.md` - Research or investigation

### Never place documentation at repository root unless it's:
- `README.md` - Main repository readme
- `CONTRIBUTING.md` - Contribution guidelines
- Other repository-level metadata files (CHANGELOG.md, LICENSE.md, CODE_OF_CONDUCT.md)

### Structure of Fix/Summary Documentation

When documenting a fix or completed work, include:

```markdown
# [Title of Issue/Fix]

## Issue Description
[Clear description of the problem]

## Root Cause
[Technical explanation of why the issue occurred]

## Solution
[Detailed explanation of the fix]

### Key Changes
[Bulleted list of specific changes made]

## Files Modified
[List of files changed with brief descriptions]

## Validation
[How the fix was tested and validated]

## Benefits
[Improvements gained from the fix]

## References
[Links to related documentation, issues, or external resources]
```

## Examples

### Good Documentation Placement

- ✅ `docs/architecture/github-oidc-vm-deployment-setup.md` - Infrastructure setup
- ✅ `docs/diagrams/automation-architecture.eraserdiagram` - Architecture diagram
- ✅ `docs/playbooks/weekly-status-report.md` - Recurring workflow
- ✅ `docs/prompts/copilot-diagnostics-prompt.md` - Canonical operational prompt
- ✅ `docs/reference/tools-and-prereqs.md` - Operational reference
- ✅ `docs/research/training-data-extraction-risks.md` - Investigation and analysis
- ✅ `docs/steps/repo-init-manual-runbook.md` - Step-by-step execution guide
- ✅ `docs/user/repository-commands.md` - End-user CLI command reference

### Bad Documentation Placement

- ❌ `docs/deployment-issues/BICEP-DEPLOYMENT-FIX.md` - `deployment-issues/` no longer exists; use `docs/architecture/`
- ❌ `docs/user-stories/US-22-IMPLEMENTATION-SUMMARY.md` - `user-stories/` no longer exists; use `docs/summary-reports/`
- ❌ `docs/plan/WORKFLOW.md` - `plan/` is unsupported; use `docs/playbooks/` or `docs/steps/` according to purpose
- ❌ `docs/SOME-RANDOM-FIX.md` - Categorize the document in a supported top-level folder
- ❌ `BICEP_DEPLOYMENT_FIX.md` - Use `docs/summary-reports/bicep-deployment-fix.md`

## Migration of Existing Files

If you find documentation outside the taxonomy defined by `docs/README.md`:
1. Use `git mv` to move them to the appropriate category folder with kebab-case name
2. Update any internal relative path references that changed
3. Update both taxonomy files if the move intentionally introduces a new top-level category
4. Commit with a clear message: "Move [filename] to [new location] for better organization"
