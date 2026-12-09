using System.Text.Json.Serialization;

namespace SteamFriendMatrix.Cli.Steam.Models;

/// <summary>
/// IPlayerService/GetOwnedGames payload. Steam omits <see cref="Games"/> when the library is not public.
/// </summary>
public sealed record OwnedGamesResponse([property: JsonPropertyName("games")] IReadOnlyList<OwnedGameDto>? Games);
