using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Spectre.Console;
using Spectre.Console.Cli;
using SteamFriendMatrix.Cli.Commands;
using SteamFriendMatrix.Cli.Games;
using SteamFriendMatrix.Cli.Infrastructure;
using SteamFriendMatrix.Cli.Profiles;
using SteamFriendMatrix.Cli.Steam;

var configuration = new ConfigurationBuilder()
	.AddEnvironmentVariables()
	.Build();

var services = new ServiceCollection();
services.AddSingleton(AnsiConsole.Console);
services.Configure<SteamOptions>(options => options.ApiKey = configuration[SteamOptions.ApiKeyEnvironmentVariable]);
services.AddSingleton<ISteamProfileUrlParser, SteamProfileUrlParser>();
services.AddSingleton<ISteamIdResolver, SteamIdResolver>();
services.AddSingleton<ICommonGameFinder, CommonGameFinder>();
services.AddSingleton<ICoopGameClassifier, CoopGameClassifier>();
services.AddSingleton<ICoopGameMatrixService, CoopGameMatrixService>();
services.AddHttpClient<ISteamWebApiClient, SteamWebApiClient>(client => client.BaseAddress = SteamWebApiClient.BaseAddress).AddStandardResilienceHandler();
services.AddHttpClient<ISteamStoreClient, SteamStoreClient>(client => client.BaseAddress = SteamStoreClient.BaseAddress).AddStandardResilienceHandler();

var app = new CommandApp<FindCoopGamesCommand>(new TypeRegistrar(services));
app.Configure(config =>
{
	config.SetApplicationName("steam-friend-matrix");
	config.AddExample("https://steamcommunity.com/id/friend-one", "https://steamcommunity.com/profiles/76561197960287930");
});

return await app.RunAsync(args);
