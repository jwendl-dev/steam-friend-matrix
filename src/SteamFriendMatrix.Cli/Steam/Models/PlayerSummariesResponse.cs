using System.Text.Json.Serialization;

namespace SteamFriendMatrix.Cli.Steam.Models;

public sealed record PlayerSummariesResponse([property: JsonPropertyName("players")] IReadOnlyList<PlayerSummaryDto>? Players);
