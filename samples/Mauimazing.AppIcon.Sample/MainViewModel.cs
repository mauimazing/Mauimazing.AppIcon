namespace Mauimazing.AppIcon.Sample;

public sealed class MainViewModel
{
	public MainViewModel(IAppIconSwitcher appIconSwitcher)
	{
		ArgumentNullException.ThrowIfNull(appIconSwitcher);

		var device = DeviceInfo.Current;

		IsSupported = appIconSwitcher.IsSupported;
		StatusGlyph = IsSupported ? "✓" : "✕";
		StatusTitle = IsSupported ? "Alternate app icons are available" : "Alternate app icons aren't available";
		StatusDetail = GetStatusDetail(IsSupported, device.Platform);

		InjectedResult = FormatBool(IsSupported);
		StaticResult = FormatBool(AppIconSwitcher.Default.IsSupported);
		SameInstanceResult = FormatBool(ReferenceEquals(appIconSwitcher, AppIconSwitcher.Default));

		Platform = $"{device.Platform} {device.VersionString}";
		Model = $"{device.Manufacturer} {device.Model}";
		Idiom = device.Idiom.ToString();
		DeviceKind = device.DeviceType == DeviceType.Virtual ? "Emulator or simulator" : "Physical device";
	}

	public bool IsSupported { get; }

	public string StatusGlyph { get; }

	public string StatusTitle { get; }

	public string StatusDetail { get; }

	public string InjectedResult { get; }

	public string StaticResult { get; }

	public string SameInstanceResult { get; }

	public string Platform { get; }

	public string Model { get; }

	public string Idiom { get; }

	public string DeviceKind { get; }

	private static string FormatBool(bool value) => value ? "true" : "false";

	private static string GetStatusDetail(bool isSupported, DevicePlatform platform)
	{
		if (platform == DevicePlatform.iOS)
		{
			return isSupported
				? "iOS lets this app switch to another icon on the Home Screen."
				: "iOS only lets an app change its icon when the app declares at least one alternate icon. This sample doesn't declare one yet.";
		}

		if (platform == DevicePlatform.Android)
		{
			return "Android can turn the launcher entries of an app on and off, so apps can switch icons on every Android version.";
		}

		return isSupported
			? "This app can change its icon on this device."
			: "The plugin can't change the app icon on this platform.";
	}
}
