using System.Globalization;
using System.Text.Json;

namespace SteamFriendMatrix.Cli.Steam;

public sealed class SteamStoreClient(HttpClient httpClient)
	: ISteamStoreClient
{
	public static readonly Uri BaseAddress = new("https://store.steampowered.com/");

	public async Task<IReadOnlySet<int>> GetCategoryIdsAsync(int appId, CancellationToken cancellationToken)
	{
		var appIdText = appId.ToString(CultureInfo.InvariantCulture);
		await using var stream = await httpClient.GetStreamAsync($"api/appdetails?appids={appIdText}&filters=categories", cancellationToken);
		using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);

		// The store returns "data": [] instead of an object when a filtered app has no matching fields,
		// so the payload is read structurally rather than deserialized into a fixed shape.
		if (document.RootElement.ValueKind != JsonValueKind.Object
			|| !document.RootElement.TryGetProperty(appIdText, out var appElement)
			|| !appElement.TryGetProperty("success", out var successElement)
			|| successElement.ValueKind != JsonValueKind.True
			|| !appElement.TryGetProperty("data", out var dataElement)
			|| dataElement.ValueKind != JsonValueKind.Object
			|| !dataElement.TryGetProperty("categories", out var categoriesElement)
			|| categoriesElement.ValueKind != JsonValueKind.Array)
		{
			return new HashSet<int>();
		}

		var categoryIds = new HashSet<int>();
		foreach (var category in categoriesElement.EnumerateArray())
		{
			if (category.TryGetProperty("id", out var idElement) && idElement.TryGetInt32(out var categoryId))
			{
				categoryIds.Add(categoryId);
			}
		}

		return categoryIds;
	}
}
