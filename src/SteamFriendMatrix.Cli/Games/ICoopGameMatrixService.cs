using SteamFriendMatrix.Cli.Games.Models;

namespace SteamFriendMatrix.Cli.Games;

/// <summary>
/// Builds the list of co-op games shared by every requested Steam profile.
/// </summary>
public interface ICoopGameMatrixService
{
	Task<CoopGameMatrixResult> FindSharedCoopGamesAsync(CoopGameMatrixRequest request, CancellationToken cancellationToken);
}
