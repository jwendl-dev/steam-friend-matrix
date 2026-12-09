using FluentAssertions;
using Moq;
using SteamFriendMatrix.Cli.Profiles;
using SteamFriendMatrix.Cli.Profiles.Models;
using SteamFriendMatrix.Cli.Steam;

namespace SteamFriendMatrix.Cli.Tests.Profiles;

[Trait("Category", "Unit")]
public sealed class SteamIdResolverTests
{
	private const string ApiKey = "test-key";

	private readonly Mock<ISteamWebApiClient> steamWebApiClient = new(MockBehavior.Strict);

	[Fact]
	public async Task ResolveAsyncWithVanityUrlReturnsResolvedSteamId()
	{
		steamWebApiClient.Setup(client => client.ResolveVanityUrlAsync("jwendl", ApiKey, It.IsAny<CancellationToken>())).ReturnsAsync("76561198000000001");
		var steamIdResolver = new SteamIdResolver(new SteamProfileUrlParser(), steamWebApiClient.Object);

		var steamId = await steamIdResolver.ResolveAsync("https://steamcommunity.com/id/jwendl/", ApiKey, CancellationToken.None);

		steamId.Should().Be("76561198000000001");
	}

	[Fact]
	public async Task ResolveAsyncWithUnknownVanityUrlThrowsSteamProfileException()
	{
		steamWebApiClient.Setup(client => client.ResolveVanityUrlAsync("missing", ApiKey, It.IsAny<CancellationToken>())).ReturnsAsync((string?)null);
		var steamIdResolver = new SteamIdResolver(new SteamProfileUrlParser(), steamWebApiClient.Object);

		var resolve = () => steamIdResolver.ResolveAsync("https://steamcommunity.com/id/missing", ApiKey, CancellationToken.None);

		await resolve.Should().ThrowAsync<SteamProfileException>();
	}

	[Fact]
	public async Task ResolveAsyncWithInvalidUrlThrowsSteamProfileException()
	{
		var steamIdResolver = new SteamIdResolver(new SteamProfileUrlParser(), steamWebApiClient.Object);

		var resolve = () => steamIdResolver.ResolveAsync("https://example.com/user", ApiKey, CancellationToken.None);

		await resolve.Should().ThrowAsync<SteamProfileException>();
	}
}
