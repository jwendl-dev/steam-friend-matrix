# GitHub Copilot Instructions

This directory contains path-specific coding standards and best practices for this project. These files are automatically applied by GitHub Copilot based on file patterns.

For task-oriented workflows that Copilot should load only when relevant, see the
[project agent skills catalog](../skills/README.md). Instructions retain durable policy and link
to skills instead of duplicating procedural workflows.

## Instruction Files

| File | Applies To | Description |
|------|------------|-------------|
| `general.instructions.md` | `**/*` | Concise repository-wide execution, file, review, and validation rules |
| `csharp.instructions.md` | `**/*.cs` | Authoritative C# baseline for naming, structure, declarations, records, DI, async, and error handling |
| `tests.instructions.md` | `**/tests/**/*.cs` | Additive xUnit, Moq, FluentAssertions, categorization, and test-isolation rules |
| `nuget.instructions.md` | `**/*.csproj`, `**/*.slnx`, `**/*.sln` | NuGet compatibility, reproducibility, and security guidelines |
| `console.instructions.md` | `**/Program.cs`, `**/Commands/**/*Command.cs` | Additive Spectre.Console and CLI composition rules |
| `bicep.instructions.md` | `**/*.bicep`, `**/*.bicepparam` | Bicep Infrastructure as Code guidelines |
| `github-actions.instructions.md` | `.github/workflows/**/*.yaml` | GitHub Actions security and validation; Azure CLI Bicep preview, protected human approval, and deployment rules |
| `powershell.instructions.md` | `**/*.ps1`, `**/*.psm1`, `**/*.psd1`, `.github/workflows/**/*.yaml` | PowerShell-last implementation policy and PowerShell authoring, security, compatibility, and testing standards |
| `documentation.instructions.md` | `**/*.md` | Documentation taxonomy, naming, and placement conventions |
| `diagrams.instructions.md` | `**/*.eraserdiagram`, `**/*.md` | Stable Eraser diagram format, storage, export, and reference policy |
| `editorconfig.instructions.md` | `**/.editorconfig` | Required EditorConfig settings and validation |

## Migration from CODING_STANDARDS.md

The content from `docs/CODING_STANDARDS.md` has been distributed across these instruction files for better organization and automatic application based on file type. The mapping is as follows:

### Content Distribution

- **GitHub Copilot General Guidelines** → `general.instructions.md`
- **Visual Studio Project Guidelines** → `general.instructions.md`
- **Editor Guidelines** → `general.instructions.md`
- **C# Style Guidelines** → `csharp.instructions.md`
- **NuGet Packages** → `nuget.instructions.md`
- **Console Applications** → `console.instructions.md`
- **Naming Conventions** → `csharp.instructions.md`
- **Dependency Injection** → `csharp.instructions.md`
- **Unit Testability** → `csharp.instructions.md`
- **Unit Test Guidelines** → `tests.instructions.md`
- **Code Structure** → `csharp.instructions.md`
- **Iteration & Review** → `general.instructions.md`
- **Bicep Style Guidelines** → `bicep.instructions.md`
- **GitHub Actions and Azure Deployment Guidelines** → `github-actions.instructions.md`
- **Documentation Organization** → `documentation.instructions.md`
- **Architecture Diagrams** → `diagrams.instructions.md`
- **EditorConfig** → `editorconfig.instructions.md`

## How GitHub Copilot Uses These Files

GitHub Copilot automatically applies these instructions when working with files that match the `applyTo` patterns specified in each file's YAML frontmatter. Each instruction file starts with a frontmatter block like:

```markdown
---
applyTo: "**/*.cs"
---
```

The `applyTo` field uses glob patterns to determine which files the instructions should apply to. For example:

- When editing a `.cs` file, `csharp.instructions.md` is applied
- When editing files in `tests/`, `tests.instructions.md` is applied
- When editing Markdown, both documentation and diagram instructions are applied
- When editing Bicep, `bicep.instructions.md` is applied
- When editing workflow YAML, `github-actions.instructions.md` is applied
- When editing PowerShell or inline workflow `pwsh`, `powershell.instructions.md` is applied

This ensures that the right coding standards are applied automatically without needing to reference a large monolithic document.

`csharp.instructions.md` is the single authoritative baseline for every C# file. Console and test
instructions are additive overlays: they link to that baseline instead of repeating its declaration,
parameter, DI, naming, or error-handling policies.

## Instructions versus skills

Use an instruction for a concise, static rule that applies to every task or to every file matching
an `applyTo` pattern. Use a skill for a detailed workflow that applies only to a recognizable task,
coordinates multiple repository surfaces, gathers evidence, or defines operational safety and
validation steps.

For example, async C# rules, Bicep conventions, workflow security requirements, and PowerShell
authoring standards belong here. End-to-end workflow validation, Azure deployment procedures,
migration diagnostics, migration operations, project-wide code review, and the PowerShell
discovery and validation workflow belong in `.github/skills/`.

Do not duplicate standards or runbooks between the two mechanisms. Skills should link to the
applicable instruction files and authoritative repository documentation. See
[`.github/skills/README.md`](../skills/README.md) for authoring and validation conventions.

Instruction files must reflect technologies present in the repository. Remove speculative guidance
rather than retaining it for possible future use.

## Local Git instructions mirror for coding agents

The tracked source of truth is `.github/instructions/`. Git-local instruction files are not versioned, and the effective Git path for them is not always the literal `.git/instructions/` path.

These scripts copy `.github/instructions/*.md` into the repository's resolved Git instructions path (for example, the path reported by `git rev-parse --git-path instructions`), so agent tooling can read them from the appropriate local Git location across standard repos, worktrees, and submodules.

## References

Documentation may reference `.github/instructions/` (tracked source of truth) instead of `docs/CODING_STANDARDS.md`:

- `README.md`
- `CONTRIBUTING.md`
- `docs/QUICKSTART.md`
- `.github/copilot-instructions.md`
- Issue templates
- Pull request templates
- Various docs/ files

The original `docs/CODING_STANDARDS.md` has been deprecated and marked for future removal.
