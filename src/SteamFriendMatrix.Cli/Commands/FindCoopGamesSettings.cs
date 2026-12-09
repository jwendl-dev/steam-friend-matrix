using System.ComponentModel;
using Spectre.Console;
using Spectre.Console.Cli;

namespace SteamFriendMatrix.Cli.Commands;

public sealed class FindCoopGamesSettings
	: CommandSettings
{
	private const int MinimumProfileCount = 2;

	[CommandArgument(0, "<profileUrls>")]
	[Description("Two or more Steam community profile URLs, for example https://steamcommunity.com/id/name or https://steamcommunity.com/profiles/76561197960287930.")]
	public string[] ProfileUrls { get; init; } = [];

	[CommandOption("-k|--api-key <KEY>")]
	[Description("Steam Web API key (https://steamcommunity.com/dev/apikey). Defaults to the STEAM_API_KEY environment variable.")]
	public string? ApiKey { get; init; }

	public override ValidationResult Validate()
	{
		var distinctCount = ProfileUrls
			.Select(profileUrl => profileUrl.Trim())
			.Distinct(StringComparer.OrdinalIgnoreCase)
			.Count();

		if (distinctCount < MinimumProfileCount)
		{
			return ValidationResult.Error($"Provide at least {MinimumProfileCount} distinct Steam profile URLs.");
		}

		return ValidationResult.Success();
	}
}
