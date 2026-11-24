namespace Mauimazing.AppIcon;

/// <summary>
/// The exception that is thrown when the system can't change the icon of the app.
/// </summary>
/// <remarks>
/// <see cref="Exception.Message"/> has the reason that the system gave, and <see cref="Exception.InnerException"/> is
/// the error of the platform when there is one.
/// </remarks>
public sealed class AppIconException : Exception
{
	/// <summary>
	/// Initializes a new instance of the <see cref="AppIconException"/> class.
	/// </summary>
	public AppIconException()
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="AppIconException"/> class with an error message.
	/// </summary>
	/// <param name="message">The message that describes the error.</param>
	public AppIconException(string? message)
		: base(message)
	{
	}

	/// <summary>
	/// Initializes a new instance of the <see cref="AppIconException"/> class with an error message and the exception
	/// that caused it.
	/// </summary>
	/// <param name="message">The message that describes the error.</param>
	/// <param name="innerException">The exception that caused this exception, or <see langword="null"/>.</param>
	public AppIconException(string? message, Exception? innerException)
		: base(message, innerException)
	{
	}
}
