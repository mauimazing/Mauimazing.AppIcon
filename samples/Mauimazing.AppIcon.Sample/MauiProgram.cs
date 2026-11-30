#if DEBUG
using Microsoft.Extensions.Logging;
#endif

namespace Mauimazing.AppIcon.Sample;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.UseMauimazingAppIcon()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("Manrope-Medium.ttf", "ManropeMedium");
				fonts.AddFont("Manrope-Bold.ttf", "ManropeBold");
				fonts.AddFont("Manrope-ExtraBold.ttf", "ManropeExtraBold");
			});

		builder.Services.AddTransient<MainViewModel>();
		builder.Services.AddTransient<MainPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
