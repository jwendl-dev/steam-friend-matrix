---
applyTo: "**/*.cs"
---

# C# Code Instructions

These rules are the authoritative C# baseline. Console and test instruction files add only
surface-specific rules.

## Language and repository context

- MUST follow the project's effective language version: explicit `LangVersion`, or the default of
  its configured .NET SDK. MUST NOT use preview features unless the task intentionally enables and
  validates `preview`.
- SHOULD use supported modern syntax when it improves clarity, including primary constructors,
  collection expressions, records, pattern matching, and global usings.
- All C# projects target .NET 10. The repository contains Spectre.Console CLI applications, a
  shared class library, a Windows Worker Service, and xUnit test projects. MUST NOT assume other
  application models or libraries without project evidence.

## Naming

- MUST use `PascalCase` for types, properties, and methods; `camelCase` for parameters, locals, and
  private fields; and `I` prefixes for interfaces.
- Private fields MUST NOT use an underscore prefix.
- Names MUST be descriptive and unambiguous and MUST NOT use abbreviations. MUST use `perforce`,
  not `p4`, and MUST NOT use test acronyms such as `sut`.
- Method names MUST express intent rather than external numeric codes
  (`IsLfsPayloadTooLargeRejection`, not `IsHttp413LfsRejection`).
- Exception variables MUST use `exception` for `Exception` and a descriptive full name for a
  specific type (`httpRequestException`, not `ex` or `e`).
- Classes and interfaces MUST use singular names unless they represent collections.

## Files and structure

- MUST indent C# with tabs displayed at width 4 and format with repository tooling.
- MUST keep one public type per file.
- MUST keep one service interface per file and one record per file.
- Records and DTOs MUST live in purpose-specific `Models/` folders.
- Interfaces MUST live at the boundary that owns the abstraction:
  - Put a contract in `CodeCleanupTool.Core` only when multiple projects intentionally share it,
    and keep it in the owning Core feature.
  - Keep project-, framework-, command-, and feature-specific contracts beside their owning
    feature.
  - Namespaces and imports MUST match the actual project and feature location.
- Services MUST expose interfaces, and consumers MUST resolve those interfaces through dependency
  injection.
- SHOULD organize code by feature and single responsibility. Treat 500 lines as a review threshold
  and 800 lines as a must-split threshold for services and orchestration-heavy classes.
- MUST decompose hand-written large classes into cohesive collaborators rather than splitting them
  across `partial` files. `partial` is allowed for generated-code patterns such as
  `[LoggerMessage]`.
- MUST remove unused scaffold files. MUST NOT use `#region`.
- MUST use braces for control statements and explicit blocks instead of inline conditionals.
- SHOULD use expression-bodied members for simple members and `[]` instead of `Array.Empty<T>()`.

## Declarations and calls

### Declaration layout

- MUST keep every declaration parameter list on one physical line, including methods, constructors,
  local functions, delegates, operators, and class, struct, and record primary constructors.
- MUST place inheritance and implemented interfaces on the following line, indented one tab.
- MUST keep every invocation argument list on one physical line. Simplify a call or extract a named
  value or focused helper when needed to keep the list readable. When a method has more than five
  cohesive parameters, prefer a domain-named C# record class as described under Parameter count.
- A long declaration is an intentional design signal. Reduce inputs or introduce a cohesive
  parameter record instead of hiding the signal through wrapping.

```csharp
// Services/CustomerProcessor.cs
public sealed class CustomerProcessor(IValidator validator, IRepository repository)
	: ICustomerProcessor
{
	public Task<Customer> ProcessAsync(CustomerRequest request, CancellationToken cancellationToken) => throw new NotImplementedException();
}

// Models/CustomerRequest.cs
public sealed record CustomerRequest(string CustomerId, string Region);
```

### Primary constructors

- Classes receiving dependencies or configuration MUST use primary constructors when possible.
- A traditional constructor MAY remain when primary-constructor syntax is not viable, such as when
  parameter types are nested in the class; document the exception until the types can be
  refactored.

### Parameter count

The correct count is the smallest set consistent with one responsibility. This applies to all
methods, including interface, implementation, static, private, and internal methods.

| Count | Requirement |
|---|---|
| 0-4 | Preferred. |
| 5 | Maximum allowance; all inputs MUST serve one cohesive responsibility. |
| 6+ | Prohibited; split responsibilities or use a cohesive parameter-object record. |

DI constructors and `[LoggerMessage]` source-generated partial methods are exempt.

- When six or more values form one concept, MUST use a domain-named positional record in the
  relevant `Models/` folder. MUST NOT create generic bags such as `MethodParameters` or unrelated
  `Options` merely to hide an oversized method.
- `CancellationToken` MUST remain a separate trailing parameter. A genuinely cross-cutting
  `IProgress<T>` MAY also remain separate.
- MUST update interfaces, implementations, call sites, and tests together.

```csharp
public sealed record RepoPushRequest(string RepositoryPath, string RemoteUrl, string Branch, int BatchSize, ForcePushMode Force);

Task<RepoPushResult> PushIncrementallyAsync(RepoPushRequest request, CancellationToken cancellationToken);
```

### No tuple types

- MUST NOT declare tuple types or create tuple expressions in maintained code. This applies to
  returns, parameters, delegates, generic arguments, collection elements, fields, properties, and
  locals at every visibility.
- MUST use a cohesive, domain-named record in its own `Models/` file for multi-value concepts.
- MAY deconstruct named records and framework key/value entries; this does not declare a tuple.

```csharp
public sealed record CapturedProcessOutput(string StandardOutput, string StandardError);

Task<CapturedProcessOutput> CaptureAsync(CancellationToken cancellationToken);
foreach (var (key, value) in properties) { /* ... */ }
```

### Behavior parameters and single responsibility

1. MUST split a method when a flag selects unrelated algorithms, workflows, side effects,
   dependencies, or substantially different control flow.
2. SHOULD use a two-value enum when both modes remain one responsibility and named modes materially
   improve a public, shared, or non-trivial API.
3. MAY use `bool` for a cohesive binary option when an enum adds no clarity. Use a named argument
   when positional meaning is unclear.

MUST NOT use adjacent positional booleans such as `Foo(true, false)`. Several cohesive options
SHOULD use a named options record when that improves clarity, but an options record MUST NOT conceal
an SRP violation. This policy does not apply to boolean results, predicates, state, expected values,
assertions, or serialized data.

Each behavior enum MUST use a concept-oriented name, give both states meaningful names, and live in
its own file in the relevant `Models/` folder.

### Dispatch and identifiers

- Enum-to-behavior translation MUST have one authoritative mapper, preferably in `Extensions/`.
  Consumers MUST reuse it. SHOULD use exhaustive switch expressions that throw
  `ArgumentOutOfRangeException` for unknown members.
- Command, message, or event dispatch SHOULD use a registry, keyed strategy, or equivalent when a
  switch would repeat the same validation, exception translation, logging, or telemetry wrapper.
- Domain command identifiers, statuses, telemetry event names, and telemetry keys MUST use shared
  enums or constants. Parse strings once at system boundaries; MUST NOT scatter literals through
  dispatch or orchestration code.
## Dependency injection and static code

- Services MUST use primary-constructor injection, expose interfaces, and be registered at
  `Program.cs` or the equivalent composition root with the correct lifetime.
- Consumers MUST depend on interfaces and MUST NOT instantiate services, repositories, clients,
  scanners, writers, or other service behavior directly.
- Records, DTOs, value objects, collections, framework value types, requests, settings, and
  exceptions MAY be constructed directly.
- Conditional or method-scoped disposable services MUST be created through an injected factory
  interface.
- MUST NOT use property injection, method injection, service locators, or global static calls to
  hide dependencies.

### Static code and service extraction

- MUST NOT add hand-written static service logic to DI service classes. Source-generated members
  such as `[LoggerMessage]` and `[GeneratedRegex]` retain their required `static partial` form.
- Extract I/O, orchestration, configuration, time, environment access, logging, or mutable state
  into cohesive interface-backed collaborators resolved through DI.
- Hand-written static extension or helper code MAY exist only when it is pure, dependency-free,
  narrowly scoped, and stable.
- Prefer an extension method for a value-level transformation. A new static helper MUST document
  why an extension or injected collaborator is not a better fit and MUST NOT perform I/O, read
  configuration, access time or environment state, log, retain mutable state, resolve services, or
  orchestrate growing workflows.
- Put extensions in `Extensions/{Type}Extensions.cs`; put an approved helper in
  `Helpers/{Purpose}Helper.cs`.

## HTTP and asynchronous work

- Production code MUST use named or typed clients registered through `IHttpClientFactory`; MUST NOT
  instantiate `HttpClient` in business logic.
- Stable client settings belong in registration. Transient operations SHOULD use the shared Polly
  resilience pipelines. MUST NOT retry non-idempotent operations without explicit idempotency.
- I/O-bound operations MUST use `async`/`await`, use the `Async` suffix, and flow
  `CancellationToken`.
- MUST NOT block asynchronous work with `.Result`, `.Wait()`, or
  `GetAwaiter().GetResult()`. MUST NOT use `async void` except for event handlers.

## Types and values

- Nullable reference types MUST remain enabled.
- SHOULD use `var` when the type is obvious and explicit types otherwise.
- Fields not reassigned after construction MUST be `readonly`.
- SHOULD use `string.IsNullOrWhiteSpace` when testing for a meaningful string. Use
  `string.IsNullOrEmpty` only when whitespace is intentionally valid.

## Error handling and results

- MUST NOT use a bare catch or silently convert an unexpected exception into `false`, `null`, or a
  success-shaped result.
- Catch the narrow expected exception, or log contextual information and return an explicit result
  carrying the failure reason.
- `OperationCanceledException` MUST propagate.
- Fallible operations whose callers need a reason SHOULD return an existing or dedicated
  `*Result` record rather than bare `bool` or `null`.
- `Try...` with `bool` and an `out` parameter MAY represent an ordinary parse or lookup miss.
  Unexpected exceptions inside it MUST still be logged or propagated.

## Tests and quality gate

- Test files MUST also follow [`tests.instructions.md`](tests.instructions.md).
- Agent-driven changes to C# source, .NET project or solution files, or applicable `.editorconfig`
  files MUST pass the [`.NET quality gate` skill](../skills/dotnet-quality-gate/SKILL.md) before
  completion or pull-request publication.
