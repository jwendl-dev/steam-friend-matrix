using SteamFriendMatrix.Cli.Steam;

namespace SteamFriendMatrix.Cli.Games;

/// <summary>
/// Classifies an app as co-op when its Steam store page lists any co-op category.
/// </summary>
public sealed class CoopGameClassifier(ISteamStoreClient steamStoreClient)
	: ICoopGameClassifier
{
	private const int CoopCategoryId = 9;
	private const int OnlineCoopCategoryId = 38;
	private const int SharedSplitScreenCoopCategoryId = 39;
	private const int LanCoopCategoryId = 48;

	private static readonly HashSet<int> CoopCategoryIds = [CoopCategoryId, OnlineCoopCategoryId, SharedSplitScreenCoopCategoryId, LanCoopCategoryId];

	public async Task<bool> IsCoopAsync(int appId, CancellationToken cancellationToken)
	{
		var categoryIds = await steamStoreClient.GetCategoryIdsAsync(appId, cancellationToken);
		return categoryIds.Overlaps(CoopCategoryIds);
	}
}
