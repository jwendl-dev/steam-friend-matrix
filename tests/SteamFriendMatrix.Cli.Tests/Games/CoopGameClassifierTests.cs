using FluentAssertions;
using Moq;
using SteamFriendMatrix.Cli.Games;
using SteamFriendMatrix.Cli.Steam;

namespace SteamFriendMatrix.Cli.Tests.Games;

[Trait("Category", "Unit")]
public sealed class CoopGameClassifierTests
{
	[Theory]
	[InlineData(new[] { 1, 9 }, true)]
	[InlineData(new[] { 38 }, true)]
	[InlineData(new[] { 39 }, true)]
	[InlineData(new[] { 48 }, true)]
	[InlineData(new[] { 1, 2, 49 }, false)]
	[InlineData(new int[0], false)]
	public async Task IsCoopAsyncWithStoreCategoriesReturnsWhetherAnyCoopCategoryIsPresent(int[] categoryIds, bool expected)
	{
		var steamStoreClient = new Mock<ISteamStoreClient>(MockBehavior.Strict);
		steamStoreClient.Setup(client => client.GetCategoryIdsAsync(570, It.IsAny<CancellationToken>())).ReturnsAsync(new HashSet<int>(categoryIds));
		var coopGameClassifier = new CoopGameClassifier(steamStoreClient.Object);

		var isCoop = await coopGameClassifier.IsCoopAsync(570, CancellationToken.None);

		isCoop.Should().Be(expected);
	}
}
