using Spectre.Console.Cli;

namespace SteamFriendMatrix.Cli.Infrastructure;

/// <summary>
/// Resolves Spectre.Console.Cli types from a Microsoft dependency injection service provider.
/// </summary>
public sealed class TypeResolver(IServiceProvider serviceProvider)
	: ITypeResolver, IDisposable
{
	public object? Resolve(Type? type) => type is null ? null : serviceProvider.GetService(type);

	public void Dispose()
	{
		if (serviceProvider is IDisposable disposable)
		{
			disposable.Dispose();
		}
	}
}
