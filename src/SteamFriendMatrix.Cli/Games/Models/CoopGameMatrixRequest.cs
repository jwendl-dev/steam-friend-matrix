namespace SteamFriendMatrix.Cli.Games.Models;

public sealed record CoopGameMatrixRequest(IReadOnlyList<string> ProfileUrls, string ApiKey);
