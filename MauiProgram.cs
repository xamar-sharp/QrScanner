using Microsoft.Extensions.Logging;
using ZXing.Net.Maui.Controls;
using ZXing.Net.Maui;

namespace QrScanner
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
                }).ConfigureMauiHandlers(handlers =>
                {
                    // Явная регистрация обработчика
                    handlers.AddHandler(
                        typeof(CameraBarcodeReaderView),
                        typeof(CameraBarcodeReaderViewHandler));
                }).UseBarcodeReader();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
