using SteamFriendMatrix.Cli.Games.Models;

namespace SteamFriendMatrix.Cli.Steam;

/// <summary>
/// Calls the Steam Web API (api.steampowered.com).
/// </summary>
public interface ISteamWebApiClient
{
	/// <summary>
	/// Resolves a custom profile vanity name to a 64-bit Steam ID, or returns <see langword="null"/> when no profile matches.
	/// </summary>
	Task<string?> ResolveVanityUrlAsync(string vanityName, string apiKey, CancellationToken cancellationToken);

	/// <summary>
	/// Gets a player's owned games, or returns <see langword="null"/> when the library is not publicly visible.
	/// </summary>
	Task<IReadOnlyList<OwnedGame>?> GetOwnedGamesAsync(string steamId, string apiKey, CancellationToken cancellationToken);

	/// <summary>
	/// Gets persona names keyed by 64-bit Steam ID. Unknown IDs are omitted.
	/// </summary>
	Task<IReadOnlyDictionary<string, string>> GetPersonaNamesAsync(IReadOnlyCollection<string> steamIds, string apiKey, CancellationToken cancellationToken);
}
