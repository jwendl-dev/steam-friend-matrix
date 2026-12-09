using SteamFriendMatrix.Cli.Games.Models;

namespace SteamFriendMatrix.Cli.Games;

public sealed class CommonGameFinder
	: ICommonGameFinder
{
	public IReadOnlyList<CommonGame> FindCommonGames(IReadOnlyList<PlayerLibrary> libraries)
	{
		if (libraries.Count == 0)
		{
			return [];
		}

		var gamesByPlayer = libraries
			.Select(library => library.Games
				.GroupBy(game => game.AppId)
				.ToDictionary(group => group.Key, group => group.First()))
			.ToList();

		var commonAppIds = gamesByPlayer
			.Skip(1)
			.Aggregate(new HashSet<int>(gamesByPlayer[0].Keys), (appIds, games) =>
			{
				appIds.IntersectWith(games.Keys);
				return appIds;
			});

		return [.. commonAppIds
			.Select(appId => CreateCommonGame(appId, libraries, gamesByPlayer))
			.OrderByDescending(game => game.TotalPlaytimeMinutes)
			.ThenBy(game => game.Name, StringComparer.OrdinalIgnoreCase)];
	}

	private static CommonGame CreateCommonGame(int appId, IReadOnlyList<PlayerLibrary> libraries, List<Dictionary<int, OwnedGame>> gamesByPlayer)
	{
		var playtimes = libraries
			.Select((library, index) => new PlayerPlaytime(library.SteamId, library.PersonaName, gamesByPlayer[index][appId].PlaytimeMinutes))
			.ToList();

		return new CommonGame(appId, gamesByPlayer[0][appId].Name, playtimes);
	}
}
