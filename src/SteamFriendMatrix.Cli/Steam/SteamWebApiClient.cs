using System.Net.Http.Json;
using SteamFriendMatrix.Cli.Games.Models;
using SteamFriendMatrix.Cli.Steam.Models;

namespace SteamFriendMatrix.Cli.Steam;

public sealed class SteamWebApiClient(HttpClient httpClient)
	: ISteamWebApiClient
{
	public static readonly Uri BaseAddress = new("https://api.steampowered.com/");

	private const int VanityMatchSuccess = 1;

	public async Task<string?> ResolveVanityUrlAsync(string vanityName, string apiKey, CancellationToken cancellationToken)
	{
		var requestUri = $"ISteamUser/ResolveVanityURL/v1/?key={Uri.EscapeDataString(apiKey)}&vanityurl={Uri.EscapeDataString(vanityName)}";
		var envelope = await httpClient.GetFromJsonAsync<ResolveVanityUrlEnvelope>(requestUri, cancellationToken);
		var response = envelope?.Response;
		if (response is null || response.Success != VanityMatchSuccess || string.IsNullOrWhiteSpace(response.SteamId))
		{
			return null;
		}

		return response.SteamId;
	}

	public async Task<IReadOnlyList<OwnedGame>?> GetOwnedGamesAsync(string steamId, string apiKey, CancellationToken cancellationToken)
	{
		var requestUri = $"IPlayerService/GetOwnedGames/v1/?key={Uri.EscapeDataString(apiKey)}&steamid={Uri.EscapeDataString(steamId)}&include_appinfo=1&include_played_free_games=1";
		var envelope = await httpClient.GetFromJsonAsync<OwnedGamesEnvelope>(requestUri, cancellationToken);
		var games = envelope?.Response?.Games;
		if (games is null)
		{
			return null;
		}

		return [.. games.Select(game => new OwnedGame(game.AppId, game.Name ?? $"App {game.AppId}", game.PlaytimeForever))];
	}

	public async Task<IReadOnlyDictionary<string, string>> GetPersonaNamesAsync(IReadOnlyCollection<string> steamIds, string apiKey, CancellationToken cancellationToken)
	{
		var joinedSteamIds = string.Join(',', steamIds);
		var requestUri = $"ISteamUser/GetPlayerSummaries/v2/?key={Uri.EscapeDataString(apiKey)}&steamids={Uri.EscapeDataString(joinedSteamIds)}";
		var envelope = await httpClient.GetFromJsonAsync<PlayerSummariesEnvelope>(requestUri, cancellationToken);
		var players = envelope?.Response?.Players ?? [];

		return players
			.Where(player => !string.IsNullOrWhiteSpace(player.PersonaName))
			.ToDictionary(player => player.SteamId, player => player.PersonaName!);
	}
}
