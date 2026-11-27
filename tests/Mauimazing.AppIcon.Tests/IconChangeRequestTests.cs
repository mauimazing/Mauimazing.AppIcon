using Microsoft.Maui.ApplicationModel;

namespace Mauimazing.AppIcon.Tests;

public sealed class IconChangeRequestTests
{
	private static readonly string[] _icons = ["forest", "sunset"];

	[Theory]
	[InlineData("sunset")]
	[InlineData(null)]
	public void ThrowIfUndeclared_DeclaredOrNullName_DoesNotThrow(string? name) =>
		Assert.Null(Record.Exception(() => IconChangeRequest.ThrowIfUndeclared(true, _icons, name)));

	[Theory]
	[InlineData("winter")]
	[InlineData("Sunset")]
	[InlineData("sunset ")]
	[InlineData("")]
	public void ThrowIfUndeclared_UndeclaredName_ThrowsArgumentException(string name)
	{
		var exception = Assert.Throws<ArgumentException>(() => IconChangeRequest.ThrowIfUndeclared(true, _icons, name));

		Assert.Equal("name", exception.ParamName);
		Assert.Contains($"'{name}'", exception.Message, StringComparison.Ordinal);
	}

	[Theory]
	[InlineData("sunset")]
	[InlineData("winter")]
	[InlineData(null)]
	public void ThrowIfUndeclared_NotSupported_DoesNotThrow(string? name) =>
		Assert.Null(Record.Exception(() => IconChangeRequest.ThrowIfUndeclared(false, _icons, name)));

	[Fact]
	public void GetRejection_Supported_ReturnsNull() =>
		Assert.Null(IconChangeRequest.GetRejection(true, TestContext.Current.CancellationToken));

	[Fact]
	public async Task GetRejection_NotSupported_ReturnsFeatureNotSupported()
	{
		var rejection = IconChangeRequest.GetRejection(false, TestContext.Current.CancellationToken);

		Assert.NotNull(rejection);
		await Assert.ThrowsAsync<FeatureNotSupportedException>(() => rejection);
	}

	[Theory]
	[InlineData(true)]
	[InlineData(false)]
	public async Task GetRejection_CanceledToken_ReturnsCanceledTask(bool isSupported)
	{
		using var cancellationTokenSource = new CancellationTokenSource();
		await cancellationTokenSource.CancelAsync();

		var rejection = IconChangeRequest.GetRejection(isSupported, cancellationTokenSource.Token);

		Assert.NotNull(rejection);
		Assert.True(rejection.IsCanceled);
	}
}
