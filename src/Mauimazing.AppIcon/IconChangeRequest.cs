namespace Mauimazing.AppIcon;

internal static class IconChangeRequest
{
	public static void ThrowIfUndeclared(bool isSupported, IReadOnlyList<string> availableIcons, string? name)
	{
		if (isSupported && name is not null && !availableIcons.Contains(name, StringComparer.Ordinal))
		{
			throw new ArgumentException(
				$"The app declares no alternate icon named '{name}'. Declare it with a MauimazingAlternateIcon item in the project file, or pass null for the primary icon.",
				nameof(name));
		}
	}

	public static Task? GetRejection(bool isSupported, CancellationToken cancellationToken)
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

		return null;
	}
}
