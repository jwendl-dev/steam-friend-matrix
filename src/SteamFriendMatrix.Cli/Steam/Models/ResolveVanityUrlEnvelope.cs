using System.Text.Json.Serialization;

namespace SteamFriendMatrix.Cli.Steam.Models;

public sealed record ResolveVanityUrlEnvelope([property: JsonPropertyName("response")] ResolveVanityUrlResponse? Response);
