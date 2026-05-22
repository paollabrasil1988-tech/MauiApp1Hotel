using Microsoft.Extensions.Logging;

namespace MauiApp1Hotel
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                    fonts.AddFont("LifeSavers-Bold.ttf", "LifeSaversBold");
                    fonts.AddFont("LifeSavers-ExtraBold.ttf", "LifeSaversExtraBold");
                    fonts.AddFont("LifeSavers-Regular.ttf", "LifeSaversRegular");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
