using System.Text.Json.Serialization;

namespace SteamFriendMatrix.Cli.Steam.Models;

public sealed record PlayerSummariesEnvelope([property: JsonPropertyName("response")] PlayerSummariesResponse? Response);
