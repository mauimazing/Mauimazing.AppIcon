using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Mauimazing.AppIcon;

/// <summary>
/// Extension methods for registering Mauimazing.AppIcon with a <see cref="MauiAppBuilder"/>.
/// </summary>
public static class MauiAppBuilderExtensions
{
	/// <summary>
	/// Registers <see cref="IAppIconSwitcher"/> as a singleton that resolves to <see cref="AppIconSwitcher.Default"/>.
	/// </summary>
	/// <param name="builder">The <see cref="MauiAppBuilder"/> to configure.</param>
	/// <returns>The same <paramref name="builder"/> instance, so calls can be chained.</returns>
	/// <exception cref="ArgumentNullException"><paramref name="builder"/> is <see langword="null"/>.</exception>
	public static MauiAppBuilder UseMauimazingAppIcon(this MauiAppBuilder builder)
	{
		ArgumentNullException.ThrowIfNull(builder);

		builder.Services.TryAddSingleton(static _ => AppIconSwitcher.Default);

		return builder;
	}
}
