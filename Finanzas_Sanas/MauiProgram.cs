using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;

namespace Finanzas_Sanas
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit() 
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                    fonts.AddFont("Raleway-Regular.ttf", "RalewayRegular");
                    fonts.AddFont("Raleway-Medium.ttf", "RalewayMedium");
                    fonts.AddFont("Raleway-SemiBold.ttf", "RalewaySemiBold");
                    fonts.AddFont("Raleway-Bold.ttf", "RalewayBold");
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}