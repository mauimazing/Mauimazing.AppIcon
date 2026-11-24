namespace Mauimazing.AppIcon;

internal sealed partial class AppIconSwitcherImplementation
{
	public bool IsSupported => false;

	public IReadOnlyList<string> AvailableIcons => [];

	public string? CurrentIcon => null;

	private static partial Task SetIconOnMainThreadAsync(string? name) =>
		Task.FromException(new FeatureNotSupportedException("This platform has no alternate app icons."));
}
