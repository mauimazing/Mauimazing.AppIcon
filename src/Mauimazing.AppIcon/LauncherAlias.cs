namespace Mauimazing.AppIcon;

internal enum LauncherAliasState
{
	Default,
	Enabled,
	Disabled,
}

internal readonly record struct LauncherAliasChange(string Alias, LauncherAliasState State);

internal static class LauncherAlias
{
	public const string Primary = "mauimazing.appicon.primary";

	private const string AlternatePrefix = "mauimazing.appicon.alternate.";

	public static string GetName(string? icon) => icon is null ? Primary : AlternatePrefix + icon;

	public static IReadOnlyList<string> GetIcons(IEnumerable<string?> components)
	{
		var hasPrimary = false;
		var icons = new List<string>();

		foreach (var component in components)
		{
			if (component is null)
			{
				continue;
			}

			if (string.Equals(component, Primary, StringComparison.Ordinal))
			{
				hasPrimary = true;
			}
			else if (component.Length > AlternatePrefix.Length && component.StartsWith(AlternatePrefix, StringComparison.Ordinal))
			{
				icons.Add(component[AlternatePrefix.Length..]);
			}
		}

		if (!hasPrimary)
		{
			return [];
		}

		icons.Sort(StringComparer.Ordinal);

		return icons.AsReadOnly();
	}

	public static string? GetCurrentIcon(IReadOnlyList<string> icons, Func<string, LauncherAliasState> getState)
	{
		if (getState(Primary) != LauncherAliasState.Disabled)
		{
			return null;
		}

		foreach (var icon in icons)
		{
			if (getState(GetName(icon)) == LauncherAliasState.Enabled)
			{
				return icon;
			}
		}

		return null;
	}

	public static IReadOnlyList<LauncherAliasChange> GetChanges(IReadOnlyList<string> icons, string? icon)
	{
		var changes = new List<LauncherAliasChange>(icons.Count + 1);

		if (icon is null)
		{
			changes.Add(new LauncherAliasChange(Primary, LauncherAliasState.Default));
		}
		else
		{
			changes.Add(new LauncherAliasChange(GetName(icon), LauncherAliasState.Enabled));
			changes.Add(new LauncherAliasChange(Primary, LauncherAliasState.Disabled));
		}

		foreach (var other in icons)
		{
			if (!string.Equals(other, icon, StringComparison.Ordinal))
			{
				changes.Add(new LauncherAliasChange(GetName(other), LauncherAliasState.Default));
			}
		}

		return changes;
	}
}
