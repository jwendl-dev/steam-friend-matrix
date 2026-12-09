---
applyTo: "**/*"
---

# General GitHub Copilot Instructions

These rules apply repository-wide. Path-specific instruction files own language and technology
standards.

## Execution

- Proceed without asking permission for routine, reversible work.
- Make reasonable evidence-based decisions when details are unspecified.
- Preserve and build on existing repository changes; do not revert unrelated work.
- Continue through implementation, validation, and cleanup unless explicitly told to stop.
- Prefer complete, reviewed changes over one-pass generation.
- Remove unused scaffold output such as `Class1.cs`, `UnitTest1.cs`, and `WeatherForecast.cs`.

## Editor and file conventions

- Code files MUST use tabs displayed at width 4 where the file's `.editorconfig` applies.
- MUST use `.yaml` rather than `.yml` and `.jpeg` rather than `.jpg` for new files. Other
  extensions remain unchanged.
- MUST follow [`.editorconfig`](../../.editorconfig) and the applicable path-specific instructions.

## Review and validation

- Review generated changes for correctness, repository conventions, and unnecessary complexity.
- Split large classes into focused collaborators rather than extending god classes.
- Use XML documentation comments when they clarify a public contract or non-obvious intent; do not
  narrate self-explanatory code.
- Use existing formatters, inspections, builds, and tests that cover the changed files.

## .NET quality gate

Changes containing C# source, .NET project or solution files, or an applicable `.editorconfig` MUST
pass the [`.NET quality gate` skill](../skills/dotnet-quality-gate/SKILL.md) before completion or
pull-request publication. The C# policies themselves live only in
[`csharp.instructions.md`](csharp.instructions.md).
