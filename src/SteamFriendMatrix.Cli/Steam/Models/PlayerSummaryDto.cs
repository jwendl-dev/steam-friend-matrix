using System.Text.Json.Serialization;

namespace SteamFriendMatrix.Cli.Steam.Models;

public sealed record PlayerSummaryDto([property: JsonPropertyName("steamid")] string SteamId, [property: JsonPropertyName("personaname")] string? PersonaName);
