using FluentAssertions;
using SteamFriendMatrix.Cli.Profiles;
using SteamFriendMatrix.Cli.Profiles.Models;

namespace SteamFriendMatrix.Cli.Tests.Profiles;

[Trait("Category", "Unit")]
public sealed class SteamProfileUrlParserTests
{
	private readonly SteamProfileUrlParser steamProfileUrlParser = new();

	[Theory]
	[InlineData("https://steamcommunity.com/profiles/76561198116736910/", SteamProfileReferenceKind.SteamId, "76561198116736910")]
	[InlineData("steamcommunity.com/profiles/76561198116736910", SteamProfileReferenceKind.SteamId, "76561198116736910")]
	[InlineData("76561198116736910", SteamProfileReferenceKind.SteamId, "76561198116736910")]
	[InlineData("https://steamcommunity.com/id/jwendl/", SteamProfileReferenceKind.VanityName, "jwendl")]
	[InlineData("https://www.steamcommunity.com/id/jwendl/games", SteamProfileReferenceKind.VanityName, "jwendl")]
	public void TryParseWithProfileUrlReturnsReference(string profileUrl, SteamProfileReferenceKind expectedKind, string expectedValue)
	{
		var parsed = steamProfileUrlParser.TryParse(profileUrl, out var reference);

		parsed.Should().BeTrue();
		reference.Should().Be(new SteamProfileReference(expectedKind, expectedValue));
	}

	[Theory]
	[InlineData("")]
	[InlineData("https://example.com/id/jwendl")]
	[InlineData("https://steamcommunity.com/profiles/not-a-steam-id")]
	[InlineData("https://steamcommunity.com/groups/somegroup")]
	[InlineData("https://steamcommunity.com/id/")]
	public void TryParseWithInvalidUrlReturnsFalse(string profileUrl)
	{
		var parsed = steamProfileUrlParser.TryParse(profileUrl, out _);

		parsed.Should().BeFalse();
	}
}
