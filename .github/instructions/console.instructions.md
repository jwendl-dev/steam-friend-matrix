---
applyTo: "**/Program.cs,**/Commands/**/*Command.cs"
---

# Console Application Instructions

These rules supplement the authoritative C# baseline in
[`csharp.instructions.md`](csharp.instructions.md). Declaration layout, parameter count, behavior
parameters, dependency injection, and static-code policy are not restated here.

## Spectre.Console

- MUST use Spectre.Console instead of `Console.WriteLine` for application output.
- Use `AnsiConsole.MarkupLine` for formatted messages, `AnsiConsole.Status` for progress,
  `AnsiConsole.Write(new Table())` for tables, and `AnsiConsole.Confirm` for confirmation.
- MUST use Spectre.Console.Cli for parsing commands. Commands inherit from `Command<TSettings>` or
  `AsyncCommand<TSettings>` and settings use `[CommandOption]` or `[CommandArgument]`.
- Command identifiers crossing process or service boundaries MUST come from the shared enum or
  constants surface, never hardcoded literals.

## Commands and dependency injection

- Spectre.Console.Cli composition roots in `Program.cs` MUST register services and bridge Microsoft
  dependency injection through `ITypeRegistrar` and `ITypeResolver`. Commands MAY be created through
  `ActivatorUtilities.GetServiceOrCreateInstance`.
- Orchestration commands that coordinate sub-commands MUST inject those instances and invoke their
  internal `RunAsync` methods rather than constructing them.

```csharp
public sealed class ScanCodeCommand(IDetectionEngine detectionEngine, IPolicyGateService policyGateService)
	: AsyncCommand<ScanCodeSettings>
{
	protected override async Task<int> ExecuteAsync(CommandContext context, ScanCodeSettings settings, CancellationToken cancellationToken)
	{
		var findings = await detectionEngine.ScanAsync(settings.SourcePath, cancellationToken);
		return (int)policyGateService.Evaluate(findings);
	}
}
```
