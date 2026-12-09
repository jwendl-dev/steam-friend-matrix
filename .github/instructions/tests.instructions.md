---
applyTo: "**/tests/**/*.cs"
---

# Test Instructions

These rules supplement the authoritative C# baseline in
[`csharp.instructions.md`](csharp.instructions.md). Test declarations, helpers, factories,
builders, fixtures, and options follow its declaration, parameter-count, tuple, behavior-parameter,
and naming policies.

## Framework and structure

- MUST use xUnit and FluentAssertions. When mocking is needed, MUST use Moq.
- MUST place tests in a separate test project.
- Test names MUST follow `MethodNameScenarioExpectedResult`.
- Tests SHOULD follow Arrange-Act-Assert with clear section comments when the phases are not already
  obvious.
- SHOULD use `[Theory]` and `[InlineData]` for data-driven cases.
- Test classes receiving fixtures SHOULD use primary constructors. An `IClassFixture<T>` test class
  SHOULD reference its fixture parameter directly rather than copy it to a backing field.
- Name the subject after its type, never `sut`. Use `cancellationTokenSource`, never `cts`.

```csharp
[Trait("Category", "Unit")]
public sealed class OrderServiceTests(OrderServiceFixture fixture)
	: IClassFixture<OrderServiceFixture>
{
	[Fact]
	public async Task GetOrdersAsyncWithNoOrdersReturnsEmpty()
	{
		// Act
		var result = await fixture.OrderService.GetOrdersAsync(CancellationToken.None);

		// Assert
		result.Should().BeEmpty();
	}
}
```

## Unit and integration categories

- Every test class MUST declare `[Trait("Category", "Unit")]` or
  `[Trait("Category", "Integration")]`.
- Unit tests MUST use mocks for external dependencies, MUST NOT call real databases, HTTP services,
  browsers, or other network services, and SHOULD complete in under five seconds.
- Integration tests MAY use local temporary files, Git repositories, or child processes. Their file
  names SHOULD end in `IntegrationTests.cs`.
- CI runs unit tests with `dotnet test --filter "Category=Unit"`. Run integration tests separately
  with `dotnet test --filter "Category=Integration"`.

## Test design

- Keep tests isolated and independent.
- Prefer one behavioral assertion per test when practical.
- Expected values, assertion values, fixture state, and results are test data, not behavior
  parameters.
- SHOULD target at least 80 percent coverage for business logic and prefer TDD for critical
  business logic and application services.

## HTTP tests

- Unit tests MUST NOT call live or network endpoints.
- Mock `HttpMessageHandler`; when production uses it, return the resulting `HttpClient` from a
  mocked `IHttpClientFactory`.
- Capture and assert request details. Verify handler calls when call count or request shape is part
  of the behavior.

```csharp
var handler = new Mock<HttpMessageHandler>(MockBehavior.Strict);
var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("{}") };
handler
	.Protected()
	.Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
	.ReturnsAsync(response);

using var httpClient = new HttpClient(handler.Object, disposeHandler: false);
var httpClientFactory = new Mock<IHttpClientFactory>(MockBehavior.Strict);
httpClientFactory.Setup(factory => factory.CreateClient(AzureMonitorAccessClient.HttpClientName)).Returns(httpClient);
```
