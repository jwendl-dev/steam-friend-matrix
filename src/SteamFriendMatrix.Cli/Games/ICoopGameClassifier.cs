namespace SteamFriendMatrix.Cli.Games;

/// <summary>
/// Determines whether a Steam app supports cooperative play.
/// </summary>
public interface ICoopGameClassifier
{
	Task<bool> IsCoopAsync(int appId, CancellationToken cancellationToken);
}
