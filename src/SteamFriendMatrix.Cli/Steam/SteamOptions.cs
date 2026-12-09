namespace SteamFriendMatrix.Cli.Steam;

/// <summary>
/// Steam settings bound from configuration. <see cref="ApiKey"/> comes from the <c>STEAM_API_KEY</c> environment variable.
/// </summary>
public sealed class SteamOptions
{
	public const string ApiKeyEnvironmentVariable = "STEAM_API_KEY";

	public string? ApiKey { get; set; }
}
