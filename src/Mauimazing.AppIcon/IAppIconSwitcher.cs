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
	/// app declares at least one alternate icon. macOS reports <see langword="false"/> for Mac Catalyst apps. On
	/// Android, the value is <see langword="true"/> when the app declares at least one alternate icon. Always
	/// <see langword="false"/> on Windows, which has no alternate app icons.
	/// </remarks>
	bool IsSupported { get; }

	/// <summary>
	/// Gets the names of the alternate icons that the app declares.
	/// </summary>
	/// <remarks>
	/// The names are the ones that the app project declares with <c>MauimazingAlternateIcon</c> items, in ordinal
	/// order. The primary icon of the app has no name and isn't in the list. The list is empty when the app declares no
	/// alternate icon, and on platforms where <see cref="IsSupported"/> is always <see langword="false"/>.
	/// </remarks>
	IReadOnlyList<string> AvailableIcons { get; }

	/// <summary>
	/// Gets the name of the alternate icon that the app shows, or <see langword="null"/> when it shows its primary
	/// icon.
	/// </summary>
	/// <remarks>
	/// The system remembers the icon, so the value is the same after the app restarts. While
	/// <see cref="SetIconAsync(string?, CancellationToken)"/> is still running, the value is the icon from before the
	/// change. Always <see langword="null"/> on platforms where <see cref="IsSupported"/> is always
	/// <see langword="false"/>.
	/// </remarks>
	string? CurrentIcon { get; }

	/// <summary>
	/// Changes the icon that the home screen shows for the app.
	/// </summary>
	/// <param name="name">
	/// The name of one of the <see cref="AvailableIcons"/>, or <see langword="null"/> to go back to the primary icon of
	/// the app.
	/// </param>
	/// <param name="cancellationToken">
	/// A token to cancel the change before the plugin asks the system for it. A change that the system has started
	/// can't be canceled.
	/// </param>
	/// <returns>A task that completes when the system has changed the icon.</returns>
	/// <remarks>
	/// <para>
	/// iOS tells the user about every change with an alert, which the app can neither hide nor change. The task
	/// completes when the user has closed the alert. The app has to be active in the foreground, and only one change
	/// can run at a time.
	/// </para>
	/// <para>
	/// Android changes the icon without telling the user. On recent Android versions, a change from the primary icon
	/// to an alternate icon closes the app when the user opened it with the primary icon, because Android removes the
	/// task of a home screen entry that goes away. The process keeps running, and the user opens the app again with
	/// the new icon. A change between alternate icons or back to the primary icon keeps the app open.
	/// </para>
	/// <para>
	/// When <paramref name="name"/> is already the current icon, the method does nothing and iOS shows no alert. You
	/// can call this method from any thread.
	/// </para>
	/// </remarks>
	/// <exception cref="ArgumentException">
	/// The app declares no alternate icon with the name <paramref name="name"/>.
	/// </exception>
	/// <exception cref="FeatureNotSupportedException">
	/// The app can't change its icon on this device. <see cref="IsSupported"/> is <see langword="false"/>.
	/// </exception>
	/// <exception cref="InvalidOperationException">
	/// On iOS, another change is still in progress, or the app isn't active in the foreground.
	/// </exception>
	/// <exception cref="AppIconException">The system couldn't change the icon.</exception>
	/// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was canceled.</exception>
	Task SetIconAsync(string? name, CancellationToken cancellationToken = default);
}
