using System;
using System.Net.Http;
using Microsoft.Maui;
using Microsoft.Maui.Hosting;
using Microsoft.Extensions.Logging;
using CreatorApp.Services;

namespace CreatorApp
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
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif

            // Register HTTP client + services
            builder.Services.AddSingleton(sp => new HttpClient { BaseAddress = new Uri("http://localhost:5270/") });
            builder.Services.AddSingleton<AuthService>(sp =>
            {
                var http = sp.GetRequiredService<HttpClient>();
                return new AuthService(http);
            });
            builder.Services.AddSingleton<ApiClient>(sp =>
            {
                var http = sp.GetRequiredService<HttpClient>();
                var auth = sp.GetRequiredService<AuthService>();
                return new ApiClient(http, auth);
            });

            // Register pages; ensure MainPage receives ApiClient so app requires StreamingAPI
            builder.Services.AddSingleton<MainPage>(sp => new MainPage(sp.GetRequiredService<ApiClient>(), sp.GetRequiredService<AuthService>()));
            builder.Services.AddTransient<Views.ManagePlaylistsPage>();
            builder.Services.AddTransient<Views.AnalyticsPage>();
            builder.Services.AddTransient<Views.ManageContentPage>();
            builder.Services.AddTransient<Views.LoginPage>();

            return builder.Build();
        }
    }
}
