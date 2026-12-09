namespace SteamFriendMatrix.Cli.Profiles;

/// <summary>
/// Resolves a Steam community profile URL to a 64-bit Steam ID.
/// </summary>
public interface ISteamIdResolver
{
	/// <exception cref="Models.SteamProfileException">The URL is not a Steam profile or the vanity name does not exist.</exception>
	Task<string> ResolveAsync(string profileUrl, string apiKey, CancellationToken cancellationToken);
}
