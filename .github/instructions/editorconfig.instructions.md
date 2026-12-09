---
applyTo: "**/.editorconfig"
---

# EditorConfig Instructions

Follow these conventions when creating or maintaining `.editorconfig` files in this repository.

## When to Create an EditorConfig

Every .NET project (any directory containing a `.csproj` or `.slnx`) **must** have an `.editorconfig` file that enforces consistent formatting. Create one when:

- Scaffolding a new project with `dotnet new`
- The project directory does not already contain an `.editorconfig`

## Required Settings

### Core Settings (All Files)

```ini
root = true

[*]
charset = utf-8
end_of_line = crlf
insert_final_newline = true
trim_trailing_whitespace = true
indent_style = tab
indent_size = 4
tab_width = 4
```

- **Always use tabs** for indentation in all code files. Never use spaces for indentation.
- Set `tab_width = 4` for consistent display across editors.
- Use CRLF line endings (Windows repository).

### Markdown Files

```ini
[*.md]
trim_trailing_whitespace = false
```

### Data Files (YAML, JSON, XML)

```ini
[*.{yaml,json,xml}]
indent_style = space
indent_size = 2
```

Data/config files use 2-space indentation for readability and ecosystem compatibility.

### C# Code Style (Required Rules)

Every `.editorconfig` for a C# project must include these rules at minimum:

| Rule | Setting | Severity |
|------|---------|----------|
| `csharp_style_namespace_declarations` | `file_scoped` | `warning` |
| `csharp_style_var_for_built_in_types` | `true` | `suggestion` |
| `csharp_style_var_when_type_is_apparent` | `true` | `suggestion` |
| `csharp_prefer_braces` | `true` | `warning` |
| `dotnet_style_require_accessibility_modifiers` | `for_non_interface_members` | `warning` |
| `dotnet_style_readonly_field` | `true` | `warning` |
| `dotnet_sort_system_directives_first` | `true` | N/A |
| `csharp_using_directive_placement` | `outside_namespace` | `warning` |
| `csharp_style_prefer_primary_constructors` | `true` | `suggestion` |
| `dotnet_style_prefer_collection_expression` | `true` | `suggestion` |
| `dotnet_code_quality_unused_parameters` | `all` | `warning` |

### Formatting Rules (Required)

```ini
csharp_new_line_before_open_brace = all
csharp_new_line_before_else = true
csharp_new_line_before_catch = true
csharp_new_line_before_finally = true
csharp_indent_case_contents = true
csharp_indent_switch_labels = true
csharp_preserve_single_line_statements = false
csharp_preserve_single_line_blocks = true
```

### Naming Conventions (Required)

Include naming rules that enforce:

- Interfaces prefixed with `I` (PascalCase)
- Types in PascalCase
- Public members in PascalCase
- Private/internal fields in camelCase
- Local variables and parameters in camelCase

### Analyzer Diagnostics (Required)

```ini
dotnet_diagnostic.IDE0005.severity = warning
dotnet_diagnostic.IDE0055.severity = warning
dotnet_diagnostic.IDE0060.severity = warning
dotnet_diagnostic.IDE0161.severity = warning
```

## Validation

The PR validation pipeline enforces these `.editorconfig` rules. After creating or modifying an
applicable `.editorconfig`, run the
[`.NET quality gate` skill](../skills/dotnet-quality-gate/SKILL.md).

## Reference Implementation

See `src/CodeCleanupTool/.editorconfig` for the canonical reference implementation that all new projects should follow.

## Common Mistakes

- ❌ Using `indent_style = space` for C# files — always use tabs
- ❌ Omitting `root = true` — causes parent directory configs to bleed in
- ❌ Setting formatting rules to `error` severity — use `warning` so `dotnet format` can fix them without blocking local builds
- ❌ Forgetting naming conventions — these catch bugs at edit-time
- ❌ Missing `insert_final_newline = true` — causes noisy diffs
