using Microsoft.Maui.ApplicationModel;

namespace Mauimazing.AppIcon.Tests;

public sealed class IconChangeRequestTests
{
	private static readonly string[] _icons = ["forest", "sunset"];

	[Fact]
	public void GetRejection_DeclaredName_ReturnsNull() =>
		Assert.Null(IconChangeRequest.GetRejection(true, _icons, "sunset", TestContext.Current.CancellationToken));

	[Fact]
	public void GetRejection_NullName_ReturnsNull() =>
		Assert.Null(IconChangeRequest.GetRejection(true, _icons, null, TestContext.Current.CancellationToken));

	[Theory]
	[InlineData("winter")]
	[InlineData("Sunset")]
	[InlineData("sunset ")]
	[InlineData("")]
	public async Task GetRejection_UndeclaredName_ReturnsArgumentException(string name)
	{
		var rejection = IconChangeRequest.GetRejection(true, _icons, name, TestContext.Current.CancellationToken);

		Assert.NotNull(rejection);
		var exception = await Assert.ThrowsAsync<ArgumentException>(() => rejection);
		Assert.Equal("name", exception.ParamName);
		Assert.Contains($"'{name}'", exception.Message, StringComparison.Ordinal);
	}

	[Theory]
	[InlineData("sunset")]
	[InlineData("winter")]
	[InlineData(null)]
	public async Task GetRejection_NotSupported_ReturnsFeatureNotSupported(string? name)
	{
		var rejection = IconChangeRequest.GetRejection(false, _icons, name, TestContext.Current.CancellationToken);

		Assert.NotNull(rejection);
		await Assert.ThrowsAsync<FeatureNotSupportedException>(() => rejection);
	}

	[Theory]
	[InlineData(true, "sunset")]
	[InlineData(true, "winter")]
	[InlineData(false, null)]
	public async Task GetRejection_CanceledToken_ReturnsCanceledTask(bool isSupported, string? name)
	{
		using var cancellationTokenSource = new CancellationTokenSource();
		await cancellationTokenSource.CancelAsync();

		var rejection = IconChangeRequest.GetRejection(isSupported, _icons, name, cancellationTokenSource.Token);

		Assert.NotNull(rejection);
		Assert.True(rejection.IsCanceled);
	}
}
