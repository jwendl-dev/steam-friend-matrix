namespace SteamFriendMatrix.Cli.Steam;

/// <summary>
/// Calls the Steam storefront API (store.steampowered.com).
/// </summary>
public interface ISteamStoreClient
{
	/// <summary>
	/// Gets the store category IDs for an app. Returns an empty set when the store has no details for the app.
	/// </summary>
	Task<IReadOnlySet<int>> GetCategoryIdsAsync(int appId, CancellationToken cancellationToken);
}
