namespace Mauimazing.AppIcon.Tests;

public sealed class AppIconExceptionTests
{
	[Fact]
	public void Constructor_WithoutArguments_HasNoInnerException() =>
		Assert.Null(new AppIconException().InnerException);

	[Fact]
	public void Constructor_WithMessage_SetsMessage()
	{
		var exception = new AppIconException("message");

		Assert.Equal("message", exception.Message);
		Assert.Null(exception.InnerException);
	}

	[Fact]
	public void Constructor_WithMessageAndInnerException_SetsThem()
	{
		var innerException = new InvalidOperationException();

		var exception = new AppIconException("message", innerException);

		Assert.Equal("message", exception.Message);
		Assert.Same(innerException, exception.InnerException);
	}
}
