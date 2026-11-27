using System.Diagnostics.CodeAnalysis;
using Android.Content;
using Android.Content.PM;

namespace Mauimazing.AppIcon;

internal sealed partial class AppIconSwitcherImplementation
{
	private static IReadOnlyList<string>? _availableIcons;

	public bool IsSupported => GetAvailableIcons().Count > 0;

	public IReadOnlyList<string> AvailableIcons => GetAvailableIcons();

	public string? CurrentIcon
	{
		get
		{
			var context = Application.Context;

			return context.PackageManager is { } packageManager
				? GetCurrentIcon(context, packageManager)
				: null;
		}
	}

	internal static void RepairLauncherAliases()
	{
		var context = Application.Context;
		var icons = GetAvailableIcons();

		if (icons.Count > 0 && context.PackageManager is { } packageManager)
		{
			Apply(context, packageManager, LauncherAlias.GetChanges(icons, GetCurrentIcon(context, packageManager)));
		}
	}

	[DynamicDependency(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor, typeof(PackageReplacedReceiver))]
	private static partial Task SetIconOnMainThreadAsync(string? name)
	{
		var context = Application.Context;
		var packageManager = context.PackageManager
			?? throw new AppIconException("Android gave the app no package manager.");

		try
		{
			Apply(context, packageManager, LauncherAlias.GetChanges(GetAvailableIcons(), name));
		}
		catch (Java.Lang.Exception exception)
		{
			throw new AppIconException($"Android couldn't change the app icon: {exception.Message}", exception);
		}

		return Task.CompletedTask;
	}

	private static void Apply(Context context, PackageManager packageManager, IReadOnlyList<LauncherAliasChange> changes)
	{
		if (OperatingSystem.IsAndroidVersionAtLeast(33))
		{
			var settings = new List<PackageManager.ComponentEnabledSetting>(changes.Count);

			foreach (var change in changes)
			{
				settings.Add(new PackageManager.ComponentEnabledSetting(
					new ComponentName(context, change.Alias),
					(int)ToPlatform(change.State),
					(int)ComponentEnableOption.DontKillApp));
			}

			packageManager.SetComponentEnabledSettings(settings);

			return;
		}

		foreach (var change in changes)
		{
			using var component = new ComponentName(context, change.Alias);

			packageManager.SetComponentEnabledSetting(component, ToPlatform(change.State), ComponentEnableOption.DontKillApp);
		}
	}

	private static string? GetCurrentIcon(Context context, PackageManager packageManager) =>
		LauncherAlias.GetCurrentIcon(GetAvailableIcons(), alias => GetState(context, packageManager, alias));

	private static LauncherAliasState GetState(Context context, PackageManager packageManager, string alias)
	{
		using var component = new ComponentName(context, alias);

		return packageManager.GetComponentEnabledSetting(component) switch
		{
			ComponentEnabledState.Default => LauncherAliasState.Default,
			ComponentEnabledState.Enabled => LauncherAliasState.Enabled,
			_ => LauncherAliasState.Disabled,
		};
	}

	private static IReadOnlyList<string> GetAvailableIcons() =>
		LazyInitializer.EnsureInitialized(ref _availableIcons, ReadAvailableIcons);

	private static IReadOnlyList<string> ReadAvailableIcons()
	{
		var context = Application.Context;

		if (context.PackageManager is not { } packageManager || context.PackageName is not { } packageName)
		{
			return [];
		}

		try
		{
			var package = GetPackageWithActivities(packageManager, packageName);

			return LauncherAlias.GetIcons(package?.Activities?.Select(static activity => activity.Name) ?? []);
		}
		catch (PackageManager.NameNotFoundException)
		{
			return [];
		}
	}

	private static PackageInfo? GetPackageWithActivities(PackageManager packageManager, string packageName)
	{
		if (OperatingSystem.IsAndroidVersionAtLeast(33))
		{
			var flags = PackageInfoFlags.Activities | PackageInfoFlags.MatchDisabledComponents;

			return packageManager.GetPackageInfo(packageName, PackageManager.PackageInfoFlags.Of((long)flags));
		}

		var disabledComponents = OperatingSystem.IsAndroidVersionAtLeast(24)
			? PackageInfoFlags.MatchDisabledComponents
			: PackageInfoFlags.DisabledComponents;

		return packageManager.GetPackageInfo(packageName, PackageInfoFlags.Activities | disabledComponents);
	}

	private static ComponentEnabledState ToPlatform(LauncherAliasState state) => state switch
	{
		LauncherAliasState.Enabled => ComponentEnabledState.Enabled,
		LauncherAliasState.Disabled => ComponentEnabledState.Disabled,
		_ => ComponentEnabledState.Default,
	};
}
