using CoreFoundation;

namespace Mauimazing.AppIcon;

internal sealed partial class AppIconSwitcherImplementation
{
	private static IReadOnlyList<string>? _availableIcons;

	private static bool _isChanging;

	private static string? _iconBeforeChange;

	public bool IsSupported => OnMainThread(static () => UIApplication.SharedApplication.SupportsAlternateIcons);

	public IReadOnlyList<string> AvailableIcons =>
		LazyInitializer.EnsureInitialized(ref _availableIcons, ReadAvailableIcons);

	public string? CurrentIcon =>
		OnMainThread(static () => _isChanging ? _iconBeforeChange : UIApplication.SharedApplication.AlternateIconName);

	private static partial Task SetIconOnMainThreadAsync(string? name)
	{
		if (_isChanging)
		{
			throw new InvalidOperationException("Another change of the app icon is still in progress.");
		}

		var application = UIApplication.SharedApplication;
		var currentIcon = application.AlternateIconName;

		if (string.Equals(currentIcon, name, StringComparison.Ordinal))
		{
			return Task.CompletedTask;
		}

		if (application.ApplicationState != UIApplicationState.Active)
		{
			throw new InvalidOperationException("The app has to be active in the foreground to change its icon.");
		}

		var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

		_iconBeforeChange = currentIcon;
		_isChanging = true;

		try
		{
			application.SetAlternateIconName(name, error => MainThread.BeginInvokeOnMainThread(() => Complete(completion, name, error)));
		}
		catch
		{
			EndChange();

			throw;
		}

		return completion.Task;
	}

	private static void Complete(TaskCompletionSource completion, string? name, NSError? error)
	{
		EndChange();

		if (error is null || string.Equals(UIApplication.SharedApplication.AlternateIconName, name, StringComparison.Ordinal))
		{
			completion.TrySetResult();

			return;
		}

		completion.TrySetException(new AppIconException(
			$"iOS couldn't change the app icon: {error.LocalizedDescription} ({error.Domain} error {error.Code})",
			new NSErrorException(error)));
	}

	private static void EndChange()
	{
		_isChanging = false;
		_iconBeforeChange = null;
	}

	private static IReadOnlyList<string> ReadAvailableIcons()
	{
		if (NSBundle.MainBundle.ObjectForInfoDictionary("CFBundleIcons") is not NSDictionary icons
			|| icons["CFBundleAlternateIcons"] is not NSDictionary alternateIcons)
		{
			return [];
		}

		var names = alternateIcons.Keys.Select(static key => key.ToString()).ToArray();

		Array.Sort(names, StringComparer.Ordinal);

		return Array.AsReadOnly(names);
	}

	private static T OnMainThread<T>(Func<T> read)
	{
		if (NSThread.IsMain)
		{
			return read();
		}

		var value = default(T)!;

		DispatchQueue.MainQueue.DispatchSync(() => value = read());

		return value;
	}
}
