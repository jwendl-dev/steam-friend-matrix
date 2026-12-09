# steam-friend-matrix

A .NET 10 command-line tool that compares two or more Steam libraries. It lists the **co-op games
that every player owns**, sorted by combined hours played (descending), with a per-player
breakdown.

## Prerequisites

- .NET 10 runtime (the .NET 10 or later SDK is needed to build)
- A [Steam Web API key](https://steamcommunity.com/dev/apikey)
- Each compared profile must set **Game details** to *Public* in its Steam privacy settings.
  Profiles that hide their playtime report 0 hours.

## Usage

```powershell
$env:STEAM_API_KEY = "<your key>"
dotnet run --project src\SteamFriendMatrix.Cli -- https://steamcommunity.com/id/name https://steamcommunity.com/profiles/76561197960287930
```

| Argument / option | Description |
|---|---|
| `<profileUrls>` | Two or more profile URLs (`/id/<vanity>` or `/profiles/<steamid64>`) or bare 64-bit Steam IDs. |
| `-k`, `--api-key <KEY>` | Steam Web API key. Defaults to the `STEAM_API_KEY` environment variable. |

## How it works

1. Vanity URLs are resolved with `ISteamUser/ResolveVanityURL`.
2. Libraries and playtime come from `IPlayerService/GetOwnedGames`, and display names come from
   `ISteamUser/GetPlayerSummaries`.
3. Games owned by every player are checked against the Steam store (`api/appdetails`). A game counts
   as co-op when it has the Co-op, Online Co-op, Shared/Split Screen Co-op, or LAN Co-op category.

## Development

```powershell
dotnet build -c Release
dotnet test --no-build -c Release --filter "Category=Unit"
```
