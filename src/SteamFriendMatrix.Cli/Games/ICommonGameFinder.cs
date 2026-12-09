using SteamFriendMatrix.Cli.Games.Models;

namespace SteamFriendMatrix.Cli.Games;

/// <summary>
/// Finds games owned by every player, sorted by combined playtime descending.
/// </summary>
public interface ICommonGameFinder
{
	IReadOnlyList<CommonGame> FindCommonGames(IReadOnlyList<PlayerLibrary> libraries);
}
