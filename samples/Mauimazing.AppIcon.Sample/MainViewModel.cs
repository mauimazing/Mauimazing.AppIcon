using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Mauimazing.AppIcon.Sample;

public sealed class MainViewModel : INotifyPropertyChanged
{
	private readonly IAppIconSwitcher _appIconSwitcher;

	private bool _isChanging;

	private string _changeStatus;

	public MainViewModel(IAppIconSwitcher appIconSwitcher)
	{
		ArgumentNullException.ThrowIfNull(appIconSwitcher);

		_appIconSwitcher = appIconSwitcher;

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

		UseIconCommand = new Command<IconChoice>(
			async choice => await UseIconAsync(choice),
			_ => _appIconSwitcher.IsSupported && !IsChanging);

		Icons = [new IconChoice(null, UseIconCommand), .. appIconSwitcher.AvailableIcons.Select(name => new IconChoice(name, UseIconCommand))];

		_changeStatus = IsSupported
			? "Tap Use to switch to an icon."
			: "This app can't change its icon on this device.";

		RefreshCurrentIcon();
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	public Command<IconChoice> UseIconCommand { get; }

	public IReadOnlyList<IconChoice> Icons { get; }

	public bool IsChanging
	{
		get => _isChanging;
		private set
		{
			if (SetProperty(ref _isChanging, value))
			{
				UseIconCommand.ChangeCanExecute();
			}
		}
	}

	public string ChangeStatus
	{
		get => _changeStatus;
		private set => SetProperty(ref _changeStatus, value);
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
				? "This app declares alternate icons, so iOS lets it change its icon on the Home Screen."
				: "iOS only lets an app change its icon when the app declares at least one alternate icon.";
		}

		if (platform == DevicePlatform.Android)
		{
			return isSupported
				? "This app declares alternate icons, so it has one home screen entry for each icon and can switch between them."
				: "The plugin only switches icons on Android when the app declares at least one alternate icon.";
		}

		return isSupported
			? "This app can change its icon on this device."
			: "The plugin can't change the app icon on this platform.";
	}

	private async Task UseIconAsync(IconChoice? choice)
	{
		if (choice is null)
		{
			return;
		}

		IsChanging = true;
		ChangeStatus = "Waiting for the system…";

		try
		{
			await _appIconSwitcher.SetIconAsync(choice.Name);

			ChangeStatus = choice.Name is null
				? "The app shows its primary icon."
				: $"The app shows the icon '{choice.Name}'.";
		}
		catch (AppIconException exception)
		{
			ChangeStatus = $"The system didn't change the icon. {exception.Message}";
		}
		catch (Exception exception)
		{
			ChangeStatus = $"The icon wasn't changed. {exception.Message}";
		}
		finally
		{
			IsChanging = false;
			RefreshCurrentIcon();
		}
	}

	private void RefreshCurrentIcon()
	{
		var currentIcon = _appIconSwitcher.CurrentIcon;

		foreach (var icon in Icons)
		{
			icon.IsCurrent = string.Equals(icon.Name, currentIcon, StringComparison.Ordinal);
		}
	}

	private bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
	{
		if (EqualityComparer<T>.Default.Equals(field, value))
		{
			return false;
		}

		field = value;
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

		return true;
	}
}
