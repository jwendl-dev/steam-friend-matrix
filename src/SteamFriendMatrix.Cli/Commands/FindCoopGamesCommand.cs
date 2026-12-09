using System.Globalization;
using Microsoft.Extensions.Options;
using Spectre.Console;
using Spectre.Console.Cli;
using SteamFriendMatrix.Cli.Games;
using SteamFriendMatrix.Cli.Games.Models;
using SteamFriendMatrix.Cli.Profiles.Models;
using SteamFriendMatrix.Cli.Steam;

namespace SteamFriendMatrix.Cli.Commands;

public sealed class FindCoopGamesCommand(ICoopGameMatrixService coopGameMatrixService, IOptions<SteamOptions> steamOptions, IAnsiConsole console)
	: AsyncCommand<FindCoopGamesSettings>
{
	private const int SuccessExitCode = 0;
	private const int FailureExitCode = 1;
	private const double MinutesPerHour = 60d;

	public override async Task<int> ExecuteAsync(CommandContext context, FindCoopGamesSettings settings, CancellationToken cancellationToken)
	{
		var apiKey = string.IsNullOrWhiteSpace(settings.ApiKey) ? steamOptions.Value.ApiKey : settings.ApiKey;
		if (string.IsNullOrWhiteSpace(apiKey))
		{
			console.MarkupLine($"[red]A Steam Web API key is required.[/] Pass [yellow]--api-key[/] or set the [yellow]{SteamOptions.ApiKeyEnvironmentVariable}[/] environment variable.");
			return FailureExitCode;
		}

		var request = new CoopGameMatrixRequest(settings.ProfileUrls, apiKey);
		try
		{
			var result = await console.Status().StartAsync("Comparing Steam libraries...", _ => coopGameMatrixService.FindSharedCoopGamesAsync(request, cancellationToken));
			WriteResult(result);
			return SuccessExitCode;
		}
		catch (SteamProfileException steamProfileException)
		{
			console.MarkupLineInterpolated($"[red]{steamProfileException.Message}[/]");
			return FailureExitCode;
		}
		catch (HttpRequestException httpRequestException)
		{
			console.MarkupLineInterpolated($"[red]Steam request failed:[/] {httpRequestException.Message}");
			return FailureExitCode;
		}
	}

	private void WriteResult(CoopGameMatrixResult result)
	{
		if (result.CoopGames.Count == 0)
		{
			console.MarkupLine("[yellow]No co-op games are shared by every library.[/]");
			return;
		}

		var table = new Table().Border(TableBorder.Rounded).Title($"Shared co-op games ({result.CoopGames.Count})");
		table.AddColumn(new TableColumn("#").RightAligned());
		table.AddColumn("Game");
		table.AddColumn(new TableColumn("Total hours").RightAligned());
		foreach (var library in result.Libraries)
		{
			table.AddColumn(new TableColumn(Markup.Escape(library.PersonaName)).RightAligned());
		}

		var rank = 1;
		foreach (var game in result.CoopGames)
		{
			var cells = new List<string> { rank.ToString(CultureInfo.InvariantCulture), Markup.Escape(game.Name), $"[bold]{FormatHours(game.TotalPlaytimeMinutes)}[/]" };
			cells.AddRange(game.Playtimes.Select(playtime => FormatHours(playtime.PlaytimeMinutes)));
			table.AddRow([.. cells]);
			rank++;
		}

		console.Write(table);
	}

	private static string FormatHours(int playtimeMinutes) => (playtimeMinutes / MinutesPerHour).ToString("N1", CultureInfo.CurrentCulture);
}
