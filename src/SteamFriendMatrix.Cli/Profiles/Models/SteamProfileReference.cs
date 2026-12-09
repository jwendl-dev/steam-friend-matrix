namespace SteamFriendMatrix.Cli.Profiles.Models;

/// <summary>
/// A parsed Steam community profile reference: either a 64-bit Steam ID or a custom vanity name.
/// </summary>
public sealed record SteamProfileReference(SteamProfileReferenceKind Kind, string Value);
