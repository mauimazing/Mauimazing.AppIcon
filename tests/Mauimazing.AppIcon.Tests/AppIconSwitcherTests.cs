using Microsoft.Maui.ApplicationModel;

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

	[Fact]
	public void Default_OnPlatformNeutralTarget_HasNoIcons()
	{
		Assert.Empty(AppIconSwitcher.Default.AvailableIcons);
		Assert.Null(AppIconSwitcher.Default.CurrentIcon);
	}

	[Theory]
	[InlineData("sunset")]
	[InlineData(null)]
	public async Task SetIconAsync_OnPlatformNeutralTarget_ThrowsFeatureNotSupported(string? name) =>
		await Assert.ThrowsAsync<FeatureNotSupportedException>(() =>
			AppIconSwitcher.Default.SetIconAsync(name, TestContext.Current.CancellationToken));

	[Fact]
	public async Task SetIconAsync_CanceledToken_ReturnsCanceledTask()
	{
		using var cancellationTokenSource = new CancellationTokenSource();
		await cancellationTokenSource.CancelAsync();

		var task = AppIconSwitcher.Default.SetIconAsync("sunset", cancellationTokenSource.Token);

		Assert.True(task.IsCanceled);
		await Assert.ThrowsAnyAsync<OperationCanceledException>(() => task);
	}

	private sealed class FakeAppIconSwitcher : IAppIconSwitcher
	{
		public bool IsSupported => true;

		public IReadOnlyList<string> AvailableIcons => [];

		public string? CurrentIcon => null;

		public Task SetIconAsync(string? name, CancellationToken cancellationToken = default) => Task.CompletedTask;
	}
}
