using Microsoft.Extensions.Logging;
using OnnxInferMaui.Services;

namespace OnnxInferMaui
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
                });

            builder.Services.AddMauiBlazorWebView();
            // 👇 将之前的异步注册代码块，替换为下面这行简单的注册 👇
            builder.Services.AddSingleton<IInferenceService, YoloInferenceService>();
            builder.Services.AddSingleton<PlottingStateService>();
#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
