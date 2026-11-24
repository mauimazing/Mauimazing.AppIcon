namespace Mauimazing.AppIcon.Tests;

public sealed class AppIconSwitcherTests : IDisposable
{
	public void Dispose() => AppIconSwitcher.SetDefault(null);

	[Fact]
	public void Default_ReturnsSameInstance()
	{
		var first = AppIconSwitcher.Default;
		var second = AppIconSwitcher.Default;

		Assert.Same(first, second);
	}

	[Fact]
	public void Default_OnPlatformNeutralTarget_IsNotSupported() =>
		Assert.False(AppIconSwitcher.Default.IsSupported);

	[Fact]
	public void SetDefault_ReplacesDefaultImplementation()
	{
		var fake = new FakeAppIconSwitcher();

		AppIconSwitcher.SetDefault(fake);

		Assert.Same(fake, AppIconSwitcher.Default);
	}

	[Fact]
	public void UseMauimazingAppIcon_RegistersDefaultAsSingleton()
	{
		var fake = new FakeAppIconSwitcher();
		AppIconSwitcher.SetDefault(fake);

		var builder = MauiApp.CreateBuilder(useDefaults: false).UseMauimazingAppIcon();
		using var services = builder.Services.BuildServiceProvider();

		Assert.Same(fake, services.GetRequiredService<IAppIconSwitcher>());
	}

	private sealed class FakeAppIconSwitcher : IAppIconSwitcher
	{
		public bool IsSupported => true;
	}
}
