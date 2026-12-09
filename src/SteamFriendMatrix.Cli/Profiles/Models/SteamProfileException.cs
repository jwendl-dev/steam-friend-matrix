namespace SteamFriendMatrix.Cli.Profiles.Models;

/// <summary>
/// Raised when a Steam profile cannot be parsed, resolved, or read.
/// </summary>
public sealed class SteamProfileException(string message)
	: Exception(message);
