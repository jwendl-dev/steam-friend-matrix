using System.Text.Json.Serialization;

namespace SteamFriendMatrix.Cli.Steam.Models;

/// <summary>
/// ISteamUser/ResolveVanityURL payload. <see cref="Success"/> is 1 when the vanity name matched.
/// </summary>
public sealed record ResolveVanityUrlResponse([property: JsonPropertyName("success")] int Success, [property: JsonPropertyName("steamid")] string? SteamId);
