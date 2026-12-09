---
name: eraser-diagram-authoring
description: "Create, update, export, or migrate repository diagrams with Eraser. Use when asked to create an architecture, sequence, entity relationship, flowchart, BPMN, or freeform diagram; update an existing Eraser diagram; export a diagram to PNG; add a diagram to documentation; or replace inline Mermaid, PlantUML, or ASCII diagram syntax."
---

# Eraser Diagram Authoring

Create a persistent Eraser source and PNG pair under `docs/diagrams/`, then integrate the pair into
repository documentation. Follow
[`diagrams.instructions.md`](../../instructions/diagrams.instructions.md) for repository policy.

## Prerequisites

- Confirm the Eraser MCP tools are available.
- Read the target markdown and any existing `.eraserdiagram` source before changing them.
- Use a descriptive kebab-case basename shared by the source and image.
- Do not include credentials, secrets, personal data, customer data, or privileged material in the
  prompt, source, image, title, or labels.

## Choose the Workflow

| Request | Eraser operation |
|---------|------------------|
| Create from a natural-language description | `eraser-create_diagram` |
| Change an existing Eraser diagram from natural-language instructions | `eraser-update_diagram` |
| Import literal DSL/JSON or preserve byte-exact source | `eraser-manually_create_diagram` or `eraser-manually_update_diagram` |
| Find an Eraser file or diagram by title | `eraser-search` |
| Retrieve the current source definition | `eraser-get_diagram` |
| Render the finished diagram | `eraser-export_diagram` |

Do not use manual operations merely because source code is available. Prefer
`eraser-create_diagram` and `eraser-update_diagram` for conceptual requests so Eraser can select
and preserve the appropriate diagram type.

## Resolve the Eraser Destination

Reuse destination context already supplied by the user:

- For an existing Eraser file, pass its `fileId` or `targetFileId`.
- For a new private file, omit `folderId` and `isTeamFile`.
- For a new shared file at the team root, set `isTeamFile: true`.
- For a new shared file in a named folder, resolve that folder and pass `folderId`.

If a new diagram has no destination context, ask whether to add it to an existing file or create a
new file. For a new file, ask whether it is private or shared. Ask for a folder only when the user
wants a shared file in a folder. Do not list folders to invent a destination.

## Create a New Diagram

1. Inspect the target documentation and relevant implementation so the diagram reflects current
   behavior.
2. Call `eraser-create_diagram` with a precise natural-language description and the resolved
   destination.
3. Leave `diagramType` unset unless the user explicitly requested a type.
4. Set `theme: "dark"` and `background: true`.
5. Record the returned Eraser `fileId` and `diagramId`.
6. Refine inaccuracies with short `eraser-update_diagram` instructions rather than re-emitting the
   full definition.

## Update an Existing Diagram

1. Read the repository `.eraserdiagram` file and search Eraser by its basename or title to identify
   the file and diagram being edited.
2. Fetch the current Eraser diagram when needed to confirm its identity and content.
3. Call `eraser-update_diagram` with the existing `fileId`, `diagramId`, and a targeted
   natural-language change.
4. Leave `diagramType` unset so the existing type is preserved.
5. Set `theme: "dark"` and `background: true` for any rendered result.

If the repository source has no corresponding Eraser object, resolve a destination and import its
literal definition with `eraser-manually_create_diagram`. The first line of repository source
declares the diagram type; pass that type as `diagramType` and pass the remaining definition as
`code`. Do not reinterpret exact source through a natural-language generation call.

## Persist Source and PNG

1. Call `eraser-get_diagram` after all edits. For a freeform diagram, set
   `includeFreeformDefinition: true`.
2. Write the returned current DSL, JSON, or XML to
   `docs/diagrams/<diagram-name>.eraserdiagram`, prefixed by the repository source type on the first
   line when the returned definition does not already contain it. Use `flow-chart` as the repository
   source declaration for an Eraser `flowchart-diagram`.
3. Ensure indentation uses tabs where indentation applies.
4. Call `eraser-export_diagram` with:

   | Parameter | Value |
   |-----------|-------|
   | `fileId` | Eraser file containing the diagram |
   | `diagramId` | Finished diagram |
   | `format` | `png` |
   | `theme` | `dark` |
   | `background` | `true` |

5. Download the returned temporary `imageUrl` as
   `docs/diagrams/<diagram-name>.png`. Do not place a temporary Eraser URL in repository
   documentation.
6. Confirm both files are non-empty before editing documentation.

If source retrieval, export, or download fails, report the failed stage and stop. Do not update
markdown to reference missing or stale artifacts.

## Integrate with Markdown

Use paths relative to the markdown file:

```markdown
![Diagram Name](../diagrams/diagram-name.png)

> Source: [diagram-name.eraserdiagram](../diagrams/diagram-name.eraserdiagram)
```

Choose accurate alt text that describes the diagram rather than repeating a generic filename.

## Migrate an Inline Diagram

1. Read the surrounding section and the complete Mermaid, PlantUML, ASCII, or other inline diagram.
2. Create an Eraser diagram that preserves its nodes, relationships, labels, direction, and
   meaningful grouping.
3. Persist and validate the source and PNG pair.
4. Replace the entire inline diagram with the standard image and source reference.
5. Search the edited markdown to confirm no portion of the migrated inline syntax remains.

Do not delete the original inline diagram until both persistent artifacts exist.

## Validation

Before reporting completion, verify:

- The `.eraserdiagram` and `.png` share one kebab-case basename under `docs/diagrams/`.
- The source matches the final Eraser diagram rather than an earlier revision.
- The PNG is non-empty and was exported with `theme: "dark"` and `background: true`.
- Markdown image and source links resolve from the edited document.
- Migrated markdown contains no Mermaid, PlantUML, ASCII, or other inline diagram syntax.
- No obsolete per-type `render*` operation was used.
- `git diff` contains no temporary URLs, identifiers, test artifacts, secrets, or unrelated changes.

## Representative Scenarios

| Scenario | Expected persistent result |
|----------|----------------------------|
| Create a new diagram | New matching source and dark solid-background PNG files, plus valid markdown references when documentation is in scope |
| Update an existing diagram | Existing source and PNG replaced from the same final Eraser revision; all current markdown references remain valid |
| Export an existing diagram | Non-empty PNG beside its matching source without a temporary Eraser URL in markdown |
| Migrate inline Mermaid | New source and PNG pair replaces the complete Mermaid block; no inline diagram syntax remains |
