using System.Text.Json.Serialization;

namespace SteamFriendMatrix.Cli.Steam.Models;

public sealed record OwnedGameDto([property: JsonPropertyName("appid")] int AppId, [property: JsonPropertyName("name")] string? Name, [property: JsonPropertyName("playtime_forever")] int PlaytimeForever);
