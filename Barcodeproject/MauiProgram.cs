using BarcodeScanning;
using Microsoft.Extensions.Logging;
using Barcodeproject.ViewModels;
using Barcodeproject.Views;
using Barcodeproject.Services;
namespace Barcodeproject
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseBarcodeScanning()
                .UseMauiMaps()
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                })
                ;
            builder.Services.AddSingleton<MapViewmodel>();
            builder.Services.AddSingleton<MapView>();
            builder.Services.AddSingleton<LocationService>();
#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
