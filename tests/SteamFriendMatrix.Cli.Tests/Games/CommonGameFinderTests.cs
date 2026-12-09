using FluentAssertions;
using SteamFriendMatrix.Cli.Games;
using SteamFriendMatrix.Cli.Games.Models;

namespace SteamFriendMatrix.Cli.Tests.Games;

[Trait("Category", "Unit")]
public sealed class CommonGameFinderTests
{
	private readonly CommonGameFinder commonGameFinder = new();

	[Fact]
	public void FindCommonGamesWithOverlappingLibrariesReturnsOnlySharedGames()
	{
		var libraries = new List<PlayerLibrary>
		{
			new("1", "Alice", [new OwnedGame(10, "Valheim", 60), new OwnedGame(20, "Portal 2", 30), new OwnedGame(30, "Solo Game", 500)]),
			new("2", "Bob", [new OwnedGame(10, "Valheim", 120), new OwnedGame(20, "Portal 2", 0)]),
			new("3", "Carol", [new OwnedGame(20, "Portal 2", 10), new OwnedGame(10, "Valheim", 0)]),
		};

		var commonGames = commonGameFinder.FindCommonGames(libraries);

		commonGames.Select(game => game.AppId).Should().BeEquivalentTo([10, 20]);
	}

	[Fact]
	public void FindCommonGamesWithSharedGamesSortsByTotalPlaytimeDescending()
	{
		var libraries = new List<PlayerLibrary>
		{
			new("1", "Alice", [new OwnedGame(10, "Low", 5), new OwnedGame(20, "High", 50), new OwnedGame(30, "Middle", 20)]),
			new("2", "Bob", [new OwnedGame(10, "Low", 5), new OwnedGame(20, "High", 0), new OwnedGame(30, "Middle", 20)]),
		};

		var commonGames = commonGameFinder.FindCommonGames(libraries);

		commonGames.Select(game => game.Name).Should().Equal("High", "Middle", "Low");
	}

	[Fact]
	public void FindCommonGamesWithSharedGameReturnsPlaytimesInLibraryOrder()
	{
		var libraries = new List<PlayerLibrary>
		{
			new("1", "Alice", [new OwnedGame(10, "Valheim", 60)]),
			new("2", "Bob", [new OwnedGame(10, "Valheim", 120)]),
		};

		var commonGame = commonGameFinder.FindCommonGames(libraries).Single();

		commonGame.Playtimes.Should().Equal(new PlayerPlaytime("1", "Alice", 60), new PlayerPlaytime("2", "Bob", 120));
	}
}
