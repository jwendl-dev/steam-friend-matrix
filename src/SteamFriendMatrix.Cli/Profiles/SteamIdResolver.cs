using SteamFriendMatrix.Cli.Profiles.Models;
using SteamFriendMatrix.Cli.Steam;

namespace SteamFriendMatrix.Cli.Profiles;

public sealed class SteamIdResolver(ISteamProfileUrlParser profileUrlParser, ISteamWebApiClient steamWebApiClient)
	: ISteamIdResolver
{
	public async Task<string> ResolveAsync(string profileUrl, string apiKey, CancellationToken cancellationToken)
	{
		if (!profileUrlParser.TryParse(profileUrl, out var reference))
		{
			throw new SteamProfileException($"'{profileUrl}' is not a Steam community profile URL.");
		}

		if (reference.Kind == SteamProfileReferenceKind.SteamId)
		{
			return reference.Value;
		}

		var steamId = await steamWebApiClient.ResolveVanityUrlAsync(reference.Value, apiKey, cancellationToken);
		return steamId ?? throw new SteamProfileException($"No Steam profile exists for custom URL '{reference.Value}'.");
	}
}
