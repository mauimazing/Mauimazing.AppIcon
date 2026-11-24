namespace Mauimazing.AppIcon;

/// <summary>
/// Switches the icon that the home screen shows for the app.
/// </summary>
/// <remarks>
/// Use <see cref="AppIconSwitcher.Default"/> for static access, or register the service with
/// <see cref="MauiAppBuilderExtensions.UseMauimazingAppIcon(MauiAppBuilder)"/> and inject
/// <see cref="IAppIconSwitcher"/>.
/// </remarks>
public interface IAppIconSwitcher
{
	/// <summary>
	/// Gets a value indicating whether the app can change its icon on the current device.
	/// </summary>
	/// <remarks>
	/// On iOS and Mac Catalyst, the value is what the system reports. iOS reports <see langword="true"/> only when the
	/// app declares at least one alternate icon. macOS reports <see langword="false"/> for Mac Catalyst apps. Always
	/// <see langword="true"/> on Android, where every version can turn the launcher entries of an app on and off.
	/// Always <see langword="false"/> on Windows, which has no alternate app icons.
	/// </remarks>
	bool IsSupported { get; }
}
