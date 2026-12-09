using System.Net;
using FluentAssertions;
using Moq;
using Moq.Protected;
using SteamFriendMatrix.Cli.Steam;

namespace SteamFriendMatrix.Cli.Tests.Steam;

[Trait("Category", "Unit")]
public sealed class SteamStoreClientTests
{
	[Fact]
	public async Task GetCategoryIdsAsyncWithCategoriesReturnsCategoryIds()
	{
		var steamStoreClient = CreateClient("""{"570":{"success":true,"data":{"categories":[{"id":1,"description":"Multi-player"},{"id":38,"description":"Online Co-op"}]}}}""", out var requestUris);

		var categoryIds = await steamStoreClient.GetCategoryIdsAsync(570, CancellationToken.None);

		categoryIds.Should().BeEquivalentTo([1, 38]);
		requestUris.Should().ContainSingle().Which.PathAndQuery.Should().Be("/api/appdetails?appids=570&filters=categories");
	}

	[Theory]
	[InlineData("""{"570":{"success":true,"data":[]}}""")]
	[InlineData("""{"570":{"success":false}}""")]
	[InlineData("null")]
	public async Task GetCategoryIdsAsyncWithoutStoreDetailsReturnsEmpty(string responseBody)
	{
		var steamStoreClient = CreateClient(responseBody, out _);

		var categoryIds = await steamStoreClient.GetCategoryIdsAsync(570, CancellationToken.None);

		categoryIds.Should().BeEmpty();
	}

	private static SteamStoreClient CreateClient(string responseBody, out List<Uri> requestUris)
	{
		var capturedRequestUris = new List<Uri>();
		var handler = new Mock<HttpMessageHandler>(MockBehavior.Strict);
		handler
			.Protected()
			.Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
			.Callback<HttpRequestMessage, CancellationToken>((request, _) => capturedRequestUris.Add(request.RequestUri!))
			.ReturnsAsync(() => new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(responseBody) });

		requestUris = capturedRequestUris;
		var httpClient = new HttpClient(handler.Object) { BaseAddress = SteamStoreClient.BaseAddress };
		return new SteamStoreClient(httpClient);
	}
}
