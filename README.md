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

## Builds and releases

The **Build and release** GitHub Actions workflow restores, builds in Release configuration, and
runs unit tests when a pull request is opened, updated, or reopened. A push to `main` runs the same
checks and, only after they pass, publishes a GitHub Release with generated notes and a
`steam-friend-matrix.zip` asset. Tags use `build-<run-number>-<run-attempt>` so every release
identifies one workflow execution, including reruns.

Extract the ZIP, install the .NET 10 runtime, set `STEAM_API_KEY`, and run:

```powershell
dotnet .\steam-friend-matrix.dll https://steamcommunity.com/id/name https://steamcommunity.com/profiles/76561197960287930
```

The package is framework-dependent and portable across Windows, Linux, and macOS; it does not
include a .NET runtime. CI installs the .NET 11 SDK for the current toolchain and .NET 10 for the
application and test runtime.

Pull-request code has read-only repository access. Only the `main`-push release job receives
`contents: write`; it does not check out or execute application code. It downloads the immutable
artifact from its own successful build and verifies the ZIP's SHA256 before publishing those same
bytes. No custom secrets or Azure resources are required.

Repository maintainers own updates to the SHA-pinned official GitHub actions and the hosted
GitHub CLI. There was no existing automation to reuse: checkout, SDK setup, and artifact transfer
use official actions, while release creation uses the runner's supported `gh release create`
command rather than a third-party release action. Each run uses one bounded GitHub-hosted Windows
build job; `main` pushes add a short release job and one day of artifact storage. There are no
dependency caches or custom deployment scripts, keeping recurring cost and review complexity
limited.
