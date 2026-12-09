using System.Collections.Concurrent;
using SteamFriendMatrix.Cli.Games.Models;
using SteamFriendMatrix.Cli.Profiles;
using SteamFriendMatrix.Cli.Profiles.Models;
using SteamFriendMatrix.Cli.Steam;

namespace SteamFriendMatrix.Cli.Games;

public sealed class CoopGameMatrixService(ISteamIdResolver steamIdResolver, ISteamWebApiClient steamWebApiClient, ICommonGameFinder commonGameFinder, ICoopGameClassifier coopGameClassifier)
	: ICoopGameMatrixService
{
	// The Steam store API is rate limited, so co-op lookups run with modest parallelism.
	private const int MaximumStoreLookupParallelism = 4;

	public async Task<CoopGameMatrixResult> FindSharedCoopGamesAsync(CoopGameMatrixRequest request, CancellationToken cancellationToken)
	{
		var steamIds = await ResolveDistinctSteamIdsAsync(request, cancellationToken);
		var libraries = await GetLibrariesAsync(steamIds, request.ApiKey, cancellationToken);
		var commonGames = commonGameFinder.FindCommonGames(libraries);
		var coopAppIds = await FindCoopAppIdsAsync(commonGames, cancellationToken);

		return new CoopGameMatrixResult(libraries, [.. commonGames.Where(game => coopAppIds.ContainsKey(game.AppId))]);
	}

	private async Task<IReadOnlyList<string>> ResolveDistinctSteamIdsAsync(CoopGameMatrixRequest request, CancellationToken cancellationToken)
	{
		var steamIds = new List<string>();
		foreach (var profileUrl in request.ProfileUrls)
		{
			var steamId = await steamIdResolver.ResolveAsync(profileUrl, request.ApiKey, cancellationToken);
			if (!steamIds.Contains(steamId))
			{
				steamIds.Add(steamId);
			}
		}

		return steamIds;
	}

	private async Task<IReadOnlyList<PlayerLibrary>> GetLibrariesAsync(IReadOnlyList<string> steamIds, string apiKey, CancellationToken cancellationToken)
	{
		var personaNames = await steamWebApiClient.GetPersonaNamesAsync(steamIds, apiKey, cancellationToken);
		var libraries = new List<PlayerLibrary>();
		foreach (var steamId in steamIds)
		{
			var personaName = personaNames.GetValueOrDefault(steamId, steamId);
			var games = await steamWebApiClient.GetOwnedGamesAsync(steamId, apiKey, cancellationToken)
				?? throw new SteamProfileException($"The game library for '{personaName}' ({steamId}) is not public. Set 'Game details' to Public in the Steam privacy settings.");
			libraries.Add(new PlayerLibrary(steamId, personaName, games));
		}

		return libraries;
	}

	private async Task<ConcurrentDictionary<int, bool>> FindCoopAppIdsAsync(IReadOnlyList<CommonGame> commonGames, CancellationToken cancellationToken)
	{
		var coopAppIds = new ConcurrentDictionary<int, bool>();
		var parallelOptions = new ParallelOptions { MaxDegreeOfParallelism = MaximumStoreLookupParallelism, CancellationToken = cancellationToken };
		await Parallel.ForEachAsync(commonGames, parallelOptions, async (game, token) =>
		{
			if (await coopGameClassifier.IsCoopAsync(game.AppId, token))
			{
				coopAppIds[game.AppId] = true;
			}
		});

		return coopAppIds;
	}
}
