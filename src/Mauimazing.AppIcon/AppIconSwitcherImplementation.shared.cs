namespace Mauimazing.AppIcon;

internal sealed partial class AppIconSwitcherImplementation : IAppIconSwitcher
{
	public Task SetIconAsync(string? name, CancellationToken cancellationToken = default) =>
		IconChangeRequest.GetRejection(IsSupported, AvailableIcons, name, cancellationToken) ?? SetIconOnPlatformAsync(name);

	private static async Task SetIconOnPlatformAsync(string? name)
	{
		try
		{
			await MainThread.InvokeOnMainThreadAsync(() => SetIconOnMainThreadAsync(name)).ConfigureAwait(false);
		}
		catch (Exception exception) when (exception is not (AppIconException or FeatureNotSupportedException or InvalidOperationException))
		{
			throw new AppIconException("The app icon couldn't be changed.", exception);
		}
	}

	private static partial Task SetIconOnMainThreadAsync(string? name);
}
