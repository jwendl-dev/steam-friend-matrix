using System.Text.Json.Serialization;

namespace SteamFriendMatrix.Cli.Steam.Models;

public sealed record OwnedGamesEnvelope([property: JsonPropertyName("response")] OwnedGamesResponse? Response);
