using System.Windows.Input;
using Myrestaurant.Model;
using Myrestaurant.Service;

namespace Myrestaurant.ViewModel
{
    /// <summary>
    /// After login: the user picks a location and how important (1-10) the food,
    /// service and price are, then sees the top 10 matching restaurants.
    /// </summary>
    public class PreferencesViewModel : BaseViewModel
    {
        private readonly AuthService _auth;

        public PreferencesViewModel(AuthService auth)
        {
            _auth = auth;
            SearchCommand = new Command(async () => await SearchAsync());
            AddRatingCommand = new Command(async () => await Shell.Current.GoToAsync(Routes.AddRating));
            HistoryCommand = new Command(async () => await Shell.Current.GoToAsync(Routes.History));
            LogoutCommand = new Command(async () =>
            {
                _auth.Logout();
                await Shell.Current.GoToAsync($"//{Routes.Home}");
            });
        }

        public ICommand AddRatingCommand { get; }

        public ICommand HistoryCommand { get; }

        public ICommand LogoutCommand { get; }

        public string Greeting => $"שלום {_auth.CurrentUser?.Username}, מה מתאים לך היום?";

        private string _location = string.Empty;
        public string Location
        {
            get => _location;
            set => SetProperty(ref _location, value);
        }

        private double _foodImportance = 5;
        public double FoodImportance
        {
            get => _foodImportance;
            set => SetProperty(ref _foodImportance, ToScore(value));
        }

        private double _serviceImportance = 5;
        public double ServiceImportance
        {
            get => _serviceImportance;
            set => SetProperty(ref _serviceImportance, ToScore(value));
        }

        private double _priceImportance = 5;
        public double PriceImportance
        {
            get => _priceImportance;
            set => SetProperty(ref _priceImportance, ToScore(value));
        }

        public ICommand SearchCommand { get; }

        /// <summary>Called by the page each time it appears.</summary>
        public async Task OnAppearingAsync()
        {
            // This screen is for logged-in users only.
            if (!_auth.IsLoggedIn)
            {
                await Shell.Current.GoToAsync($"//{Routes.Home}");
                return;
            }
            OnPropertyChanged(nameof(Greeting));
        }

        private async Task SearchAsync()
        {
            if (Location.Trim().Length < AddRatingViewModel.MinTextLength)
            {
                ErrorMessage = "יש להזין מיקום (לפחות 2 תווים)";
                return;
            }

            ErrorMessage = string.Empty;
            var criteria = new SearchCriteria
            {
                Location = Location.Trim(),
                FoodImportance = (int)FoodImportance,
                ServiceImportance = (int)ServiceImportance,
                PriceImportance = (int)PriceImportance,
            };

            await Shell.Current.GoToAsync(Routes.Results,
                new ShellNavigationQueryParameters { { ResultsViewModel.CriteriaKey, criteria } });
        }
    }
}
