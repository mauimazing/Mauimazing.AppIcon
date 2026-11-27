namespace Mauimazing.AppIcon.Tests;

public sealed class LauncherAliasTests
{
	private const string PrimaryAlias = "mauimazing.appicon.primary";

	private const string ForestAlias = "mauimazing.appicon.alternate.forest";

	private const string MidnightAlias = "mauimazing.appicon.alternate.midnight";

	private const string SunsetAlias = "mauimazing.appicon.alternate.sunset";

	private static readonly string[] _icons = ["forest", "midnight", "sunset"];

	[Fact]
	public void GetName_Null_ReturnsPrimaryAlias() =>
		Assert.Equal(PrimaryAlias, LauncherAlias.GetName(null));

	[Fact]
	public void GetName_Icon_ReturnsAlternateAlias() =>
		Assert.Equal(SunsetAlias, LauncherAlias.GetName("sunset"));

	[Fact]
	public void GetIcons_PrimaryAndAlternateAliases_ReturnsIconsInOrdinalOrder()
	{
		string?[] components = [SunsetAlias, "crc64.MainActivity", PrimaryAlias, ForestAlias, MidnightAlias];

		Assert.Equal(_icons, LauncherAlias.GetIcons(components));
	}

	[Fact]
	public void GetIcons_NoPrimaryAlias_ReturnsEmpty()
	{
		string?[] components = ["crc64.MainActivity", ForestAlias, SunsetAlias];

		Assert.Empty(LauncherAlias.GetIcons(components));
	}

	[Fact]
	public void GetIcons_OtherComponents_IgnoresThem()
	{
		string?[] components =
		[
			PrimaryAlias,
			null,
			"crc64.MainActivity",
			"mauimazing.appicon.alternate.",
			"mauimazing.appicon.PackageReplacedReceiver",
			"com.example.mauimazing.appicon.alternate.winter",
			ForestAlias,
		];

		Assert.Equal(["forest"], LauncherAlias.GetIcons(components));
	}

	[Fact]
	public void GetIcons_NoComponents_ReturnsEmpty() =>
		Assert.Empty(LauncherAlias.GetIcons([]));

	[Fact]
	public void GetCurrentIcon_EveryAliasInDefaultState_ReturnsNull() =>
		Assert.Null(LauncherAlias.GetCurrentIcon(_icons, static _ => LauncherAliasState.Default));

	[Fact]
	public void GetCurrentIcon_PrimaryDisabledAndAlternateEnabled_ReturnsTheAlternateIcon()
	{
		var states = new Dictionary<string, LauncherAliasState>
		{
			[PrimaryAlias] = LauncherAliasState.Disabled,
			[MidnightAlias] = LauncherAliasState.Enabled,
		};

		Assert.Equal("midnight", LauncherAlias.GetCurrentIcon(_icons, alias => states.GetValueOrDefault(alias)));
	}

	[Fact]
	public void GetCurrentIcon_PrimaryDisabledAndNoAlternateEnabled_ReturnsNull()
	{
		var states = new Dictionary<string, LauncherAliasState>
		{
			[PrimaryAlias] = LauncherAliasState.Disabled,
		};

		Assert.Null(LauncherAlias.GetCurrentIcon(_icons, alias => states.GetValueOrDefault(alias)));
	}

	[Theory]
	[InlineData(false)]
	[InlineData(true)]
	public void GetCurrentIcon_PrimaryNotDisabledAndAlternateEnabled_ReturnsNull(bool isPrimaryEnabled)
	{
		var states = new Dictionary<string, LauncherAliasState>
		{
			[PrimaryAlias] = isPrimaryEnabled ? LauncherAliasState.Enabled : LauncherAliasState.Default,
			[ForestAlias] = LauncherAliasState.Enabled,
		};

		Assert.Null(LauncherAlias.GetCurrentIcon(_icons, alias => states.GetValueOrDefault(alias)));
	}

	[Fact]
	public void GetChanges_Null_ResetsEveryAliasToDefault()
	{
		LauncherAliasChange[] expected =
		[
			new(PrimaryAlias, LauncherAliasState.Default),
			new(ForestAlias, LauncherAliasState.Default),
			new(MidnightAlias, LauncherAliasState.Default),
			new(SunsetAlias, LauncherAliasState.Default),
		];

		Assert.Equal(expected, LauncherAlias.GetChanges(_icons, null));
	}

	[Fact]
	public void GetChanges_Icon_EnablesItsAliasBeforeItDisablesThePrimaryAlias()
	{
		LauncherAliasChange[] expected =
		[
			new(MidnightAlias, LauncherAliasState.Enabled),
			new(PrimaryAlias, LauncherAliasState.Disabled),
			new(ForestAlias, LauncherAliasState.Default),
			new(SunsetAlias, LauncherAliasState.Default),
		];

		Assert.Equal(expected, LauncherAlias.GetChanges(_icons, "midnight"));
	}

	[Theory]
	[InlineData(null)]
	[InlineData("forest")]
	[InlineData("midnight")]
	[InlineData("sunset")]
	public void GetChanges_AnyIcon_NeverDisablesAnAlternateAlias(string? icon)
	{
		var changes = LauncherAlias.GetChanges(_icons, icon);

		Assert.DoesNotContain(changes, static change => change.State == LauncherAliasState.Disabled && change.Alias != PrimaryAlias);
	}

	[Theory]
	[InlineData(null)]
	[InlineData("forest")]
	[InlineData("midnight")]
	[InlineData("sunset")]
	public void GetChanges_AnyIcon_ChangesEveryAliasOnce(string? icon)
	{
		var aliases = LauncherAlias.GetChanges(_icons, icon).Select(static change => change.Alias).ToArray();

		Assert.Equal(_icons.Length + 1, aliases.Length);
		Assert.Equal(aliases.Length, aliases.Distinct(StringComparer.Ordinal).Count());
	}
}
