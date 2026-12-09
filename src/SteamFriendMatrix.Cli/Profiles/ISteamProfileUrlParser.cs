using System.Diagnostics.CodeAnalysis;
using SteamFriendMatrix.Cli.Profiles.Models;

namespace SteamFriendMatrix.Cli.Profiles;

/// <summary>
/// Parses Steam community profile URLs such as <c>https://steamcommunity.com/id/name</c> or
/// <c>https://steamcommunity.com/profiles/76561197960287930</c>. A bare 64-bit Steam ID is also accepted.
/// </summary>
public interface ISteamProfileUrlParser
{
	bool TryParse(string profileUrl, [NotNullWhen(true)] out SteamProfileReference? reference);
}
