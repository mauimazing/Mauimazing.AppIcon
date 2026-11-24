namespace Mauimazing.AppIcon;

/// <summary>
/// Provides static access to the <see cref="IAppIconSwitcher"/> implementation for the current platform.
/// </summary>
public static class AppIconSwitcher
{
	private static IAppIconSwitcher? _defaultImplementation;

	/// <summary>
	/// Gets the default <see cref="IAppIconSwitcher"/> implementation for the current platform.
	/// </summary>
	public static IAppIconSwitcher Default =>
		LazyInitializer.EnsureInitialized(ref _defaultImplementation, static () => new AppIconSwitcherImplementation());

	internal static void SetDefault(IAppIconSwitcher? implementation) =>
		Volatile.Write(ref _defaultImplementation, implementation);
}
