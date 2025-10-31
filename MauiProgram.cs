using Microsoft.Extensions.Logging;

namespace ecommerce;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenRunde-Regular.otf", "OpenRundeRegular");
                fonts.AddFont("OpenRunde-Medium.otf", "OpenRundeMedium");
                fonts.AddFont("OpenRunde-Semibold.otf", "OpenRundeSemibold");
                fonts.AddFont("OpenRunde-Bold.otf", "OpenRundebold");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}