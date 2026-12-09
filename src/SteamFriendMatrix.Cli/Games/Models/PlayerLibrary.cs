namespace SteamFriendMatrix.Cli.Games.Models;

public sealed record PlayerLibrary(string SteamId, string PersonaName, IReadOnlyList<OwnedGame> Games);
