---
applyTo: "**/*.eraserdiagram,**/*.md"
---

# Architecture Diagram Policy

## Required Format

- Use Eraser.io for all repository diagrams.
- Store source files in `docs/diagrams/` with the `.eraserdiagram` extension.
- Export a matching `.png` file beside every source file.
- Give both files the same descriptive kebab-case basename.
- Use tabs for indentation in `.eraserdiagram` files.
- Declare the diagram type at the start of DSL source. Supported types include
  `cloud-architecture-diagram`, `entity-relationship-diagram`, `sequence-diagram`, `flow-chart`,
  `bpmn-diagram`, and `freeform-diagram`.

Do not embed Mermaid, PlantUML, ASCII art, or any other inline diagram syntax in markdown. Migrate
existing inline diagrams to an Eraser source and PNG pair when encountered.

## Export Appearance

Export PNG files with a dark theme and solid background:

- `theme: "dark"`
- `background: true`

This is required for consistent contrast in light and dark GitHub themes.

## Markdown References

Reference both artifacts with paths relative to the markdown file. For markdown in a `docs/`
category directory, use:

```markdown
![Diagram Name](../diagrams/diagram-name.png)

> Source: [diagram-name.eraserdiagram](../diagrams/diagram-name.eraserdiagram)
```

For repository-root markdown such as `README.md`, use:

```markdown
![Diagram Name](docs/diagrams/diagram-name.png)

> Source: [diagram-name.eraserdiagram](docs/diagrams/diagram-name.eraserdiagram)
```

Use accurate, descriptive alt text.

## Authoring and Export Workflow

Use the
[`eraser-diagram-authoring` skill](../skills/eraser-diagram-authoring/SKILL.md)
to create or update Eraser diagrams, export PNG files, integrate markdown references, and migrate
inline diagrams. The skill defines current Eraser MCP operations, destination handling, failure
behavior, and validation.

## References

- [Eraser agent integration documentation](https://docs.eraser.io/docs/using-ai-agent-integrations)
- [Eraser MCP repository](https://github.com/eraserlabs/eraser-io/tree/main/packages/eraser-mcp)
