---
name: github-actions-authoring-validation
description: Create, change, review, or validate repository GitHub Actions workflows. Use for .github/workflows YAML, triggers, permissions, action provenance, reusable workflows, concurrency, artifacts, caches, shell steps, or actionlint failures.
---

# GitHub Actions Authoring and Validation

Use this workflow for active files under `.github/workflows/`. Apply
[`github-actions.instructions.md`](../../instructions/github-actions.instructions.md) throughout.
For Azure authentication or deployment, also use
[`azure-github-actions-deployment`](../azure-github-actions-deployment/SKILL.md).

## 1. Discover before editing

1. Inspect the working tree and preserve unrelated changes.
2. Read the target workflow, every caller or called workflow, referenced local action or script,
   path-filtered inputs, and tests that assert workflow text or behavior.
3. Inventory existing workflows and scripts that already perform the requested operation.
4. Read `.github/actionlint.yaml` and determine the smallest existing validation path.
5. Classify each event and job as trusted or untrusted, read-only or state-changing, and privileged
   or unprivileged. Trace secrets, artifacts, caches, outputs, and checked-out code across those
   boundaries.
6. For every external action or reusable workflow, verify the upstream owner, repository, release,
   full commit SHA, maintenance status, requested permissions, inputs, outputs, and update owner.

Do not install a validator, create a new automation framework, or rewrite unrelated workflows merely
to make the target change pass.

## 2. Choose the smallest coherent design

Prioritize security/correctness, total cost, reviewability, then reuse.

- Extend an existing workflow when it has the same trigger and trust boundary.
- Use a same-repository callable workflow for repeated job orchestration and a composite action or
  tested script for repeated steps. Do not force reuse across different permission or environment
  boundaries.
- Keep the workflow declarative. Prefer native triggers (`paths`, branch and event filters),
  conditions, outputs, environments, concurrency, and artifact features over shell that duplicates
  those capabilities. Remember that a workflow skipped by a path filter can leave a required check
  pending; for a required check, use an unconditional trigger and gate only the work at job/step
  level. Move repeated or complex shell into the repository's established script surface and add
  focused tests there.
- Build once and promote the same artifact. Make the producer, digest, retention, consumers, and
  trust boundary explicit.
- Use GitHub-hosted runners unless a documented network or security constraint requires the
  repository's existing private runner.
- For Bicep deployment, follow the Azure deployment skill's native CLI preview and protected human
  approval flow. Do not infer a need for hash gates, custom formatters, or test frameworks from
  general fail-closed or drift-review guidance.

Before adding a new action or custom script, record the five decisions required by the instruction:
security, recurring cost, maintenance owner, review complexity, and why existing automation cannot
be reused.

## 3. Author safely

1. Keep `.yaml`, names, trigger filters, `needs`, permissions, environment, concurrency, timeouts,
   outputs, and failure behavior explicit.
2. Default token permissions to none or read-only and elevate only the job that needs it.
3. Pin external dependencies to full commit SHAs with reviewed release comments. Prefer relative
   references for same-repository workflows and actions.
4. Validate untrusted input before use. Pass GitHub context through environment variables rather
   than interpolating it into shell source.
5. Fail closed at every security, build, scan, preview, deploy, and verification gate.
6. Keep artifacts minimal, immutable, digest-addressable, and short-lived. Keep privileged jobs from
   consuming untrusted artifacts or caches.
7. Add concise run summaries and actionable errors without emitting sensitive values.
8. Update path filters, callers, documentation, and workflow-contract tests in the same change.

## 4. Validate from the repository root

Run the smallest checks first, then the repository-wide workflow syntax check:

```powershell
actionlint -config-file .github/actionlint.yaml .github/workflows/<changed-workflow>.yaml
$workflows = Get-ChildItem .github/workflows -Filter *.yaml | Select-Object -ExpandProperty FullName
actionlint -config-file .github/actionlint.yaml @workflows
```

When changing a skill, validate the complete skill catalog:

```powershell
Push-Location .github
try {
	gh skill publish --dry-run
}
finally {
	Pop-Location
}
```

Also:

1. Run existing tests that name or parse the changed workflow or its scripts.
2. Confirm each `uses:` reference is a relative same-commit reference or a 40-character upstream
   commit, and that its release comment matches the verified tag.
3. Confirm every repository-relative Markdown link resolves and every command/action input exists.
4. Review changed triggers, permissions, environment gates, concurrency, timeouts, artifact
   retention, and `if:` expressions manually; YAML syntax alone cannot prove their semantics.
5. Inspect the final diff for secret values, tenant or subscription identifiers, accidental workflow
   activation, broad permissions, unrelated formatting, and duplicated automation.

Do not run a workflow, publish an artifact, alter repository settings, or perform a deployment as a
validation shortcut.

## 5. Report failures precisely

Record the file and line, command, exit code, sanitized diagnostic, and classification:

- YAML or expression syntax;
- action input, output, or immutable-reference mismatch;
- unsafe trigger, permission, artifact, cache, or secret boundary;
- missing local tool or repository prerequisite;
- referenced script/test failure; or
- external action or documentation lookup failure.

Fix the smallest root cause and rerun the failing check before the full workflow validation. If
blocked, state what passed, the first failure, whether it predates the change, and the exact owner or
prerequisite needed. Never hide a validation failure behind a success-shaped fallback.

## 6. Completion evidence

Report the changed workflow contract, reused automation, permissions and trust boundaries, immutable
dependency provenance, validation commands, and any separately tracked remediation. Keep all
examples and output free of credentials, customer data, privileged material, and sensitive
deployment results.

## References

- [Workflow instruction](../../instructions/github-actions.instructions.md)
- [Repository actionlint configuration](../../actionlint.yaml)
- [Azure deployment skill](../azure-github-actions-deployment/SKILL.md)
- [GitHub secure use reference](https://docs.github.com/en/actions/reference/security/secure-use)
- [GitHub workflow syntax](https://docs.github.com/en/actions/reference/workflows-and-actions/workflow-syntax)
- [GitHub reusable workflows](https://docs.github.com/en/actions/how-tos/reuse-automations/reuse-workflows)
