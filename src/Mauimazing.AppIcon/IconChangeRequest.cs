namespace Mauimazing.AppIcon;

internal static class IconChangeRequest
{
	public static Task? GetRejection(bool isSupported, IReadOnlyList<string> availableIcons, string? name, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return Task.FromCanceled(cancellationToken);
		}

		if (!isSupported)
		{
			return Task.FromException(new FeatureNotSupportedException(
				$"The app can't change its icon on this device. Check {nameof(IAppIconSwitcher)}.{nameof(IAppIconSwitcher.IsSupported)} first."));
		}

		if (name is not null && !availableIcons.Contains(name, StringComparer.Ordinal))
		{
			return Task.FromException(new ArgumentException(
				$"The app declares no alternate icon named '{name}'. Declare it with a MauimazingAlternateIcon item in the project file, or pass null for the primary icon.",
				nameof(name)));
		}

		return null;
	}
}
