namespace SteamFriendMatrix.Cli.Games.Models;

/// <summary>
/// A game owned by every compared player, with each player's playtime in input order.
/// </summary>
public sealed record CommonGame(int AppId, string Name, IReadOnlyList<PlayerPlaytime> Playtimes)
{
	public int TotalPlaytimeMinutes => Playtimes.Sum(playtime => playtime.PlaytimeMinutes);
}
