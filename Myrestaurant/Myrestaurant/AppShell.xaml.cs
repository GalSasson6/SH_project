using Myrestaurant.View;

namespace Myrestaurant
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Screens that are opened on top of the home screen.
            Routing.RegisterRoute(Routes.Register, typeof(RegisterPage));
            Routing.RegisterRoute(Routes.Login, typeof(LoginPage));
            Routing.RegisterRoute(Routes.AddRating, typeof(AddRatingPage));
            Routing.RegisterRoute(Routes.Preferences, typeof(PreferencesPage));
            Routing.RegisterRoute(Routes.Results, typeof(ResultsPage));
            Routing.RegisterRoute(Routes.History, typeof(HistoryPage));
        }
    }
}
