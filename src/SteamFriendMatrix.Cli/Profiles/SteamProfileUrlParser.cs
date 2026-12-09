using System.Diagnostics.CodeAnalysis;
using SteamFriendMatrix.Cli.Profiles.Models;

namespace SteamFriendMatrix.Cli.Profiles;

public sealed class SteamProfileUrlParser
	: ISteamProfileUrlParser
{
	private const string SteamCommunityHost = "steamcommunity.com";
	private const string ProfilesSegment = "profiles";
	private const string VanitySegment = "id";
	private const int SteamIdLength = 17;

	public bool TryParse(string profileUrl, [NotNullWhen(true)] out SteamProfileReference? reference)
	{
		reference = null;
		if (string.IsNullOrWhiteSpace(profileUrl))
		{
			return false;
		}

		var trimmed = profileUrl.Trim();
		if (IsSteamId(trimmed))
		{
			reference = new SteamProfileReference(SteamProfileReferenceKind.SteamId, trimmed);
			return true;
		}

		var candidate = trimmed.Contains("://", StringComparison.Ordinal) ? trimmed : $"https://{trimmed}";
		if (!Uri.TryCreate(candidate, UriKind.Absolute, out var uri) || !IsSteamCommunityHost(uri.Host))
		{
			return false;
		}

		var segments = uri.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries);
		if (segments.Length < 2)
		{
			return false;
		}

		var value = Uri.UnescapeDataString(segments[1]);
		if (string.Equals(segments[0], ProfilesSegment, StringComparison.OrdinalIgnoreCase) && IsSteamId(value))
		{
			reference = new SteamProfileReference(SteamProfileReferenceKind.SteamId, value);
			return true;
		}

		if (string.Equals(segments[0], VanitySegment, StringComparison.OrdinalIgnoreCase))
		{
			reference = new SteamProfileReference(SteamProfileReferenceKind.VanityName, value);
			return true;
		}

		return false;
	}

	private static bool IsSteamId(string value) => value.Length == SteamIdLength && value.All(char.IsAsciiDigit);

	private static bool IsSteamCommunityHost(string host) => string.Equals(host, SteamCommunityHost, StringComparison.OrdinalIgnoreCase) || host.EndsWith($".{SteamCommunityHost}", StringComparison.OrdinalIgnoreCase);
}
