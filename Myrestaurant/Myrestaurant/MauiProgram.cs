using Microsoft.Extensions.Logging;
using Myrestaurant.Service;
using Myrestaurant.View;
using Myrestaurant.ViewModel;

namespace Myrestaurant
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

            // Services - one shared instance for the whole app.
            builder.Services.AddSingleton<DatabaseService>();
            builder.Services.AddSingleton<AuthService>();
            builder.Services.AddSingleton<RecommendationService>();

            // ViewModels and Views - a new instance each time a screen opens.
            builder.Services.AddTransient<WelcomeViewModel>();
            builder.Services.AddTransient<HomeViewModel>();
            builder.Services.AddTransient<RegisterViewModel>();
            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<AddRatingViewModel>();
            builder.Services.AddTransient<PreferencesViewModel>();
            builder.Services.AddTransient<ResultsViewModel>();
            builder.Services.AddTransient<HistoryViewModel>();

            builder.Services.AddTransient<WelcomePage>();
            builder.Services.AddTransient<HomePage>();
            builder.Services.AddTransient<RegisterPage>();
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<AddRatingPage>();
            builder.Services.AddTransient<PreferencesPage>();
            builder.Services.AddTransient<ResultsPage>();
            builder.Services.AddTransient<HistoryPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
