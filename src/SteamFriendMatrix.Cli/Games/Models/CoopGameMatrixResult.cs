namespace SteamFriendMatrix.Cli.Games.Models;

public sealed record CoopGameMatrixResult(IReadOnlyList<PlayerLibrary> Libraries, IReadOnlyList<CommonGame> CoopGames);
