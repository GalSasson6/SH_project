using System.Windows.Input;
using Myrestaurant.Model;
using Myrestaurant.Service;

namespace Myrestaurant.ViewModel
{
    /// <summary>
    /// Add-rating screen: restaurant name, location and 1-10 scores for food, service and price.
    /// Submitting saves the rating and goes back to the home screen.
    /// </summary>
    public class AddRatingViewModel : BaseViewModel
    {
        public const int MinTextLength = 2;
        public const int MaxTextLength = 50;

        private readonly DatabaseService _database;
        private readonly AuthService _auth;

        public AddRatingViewModel(DatabaseService database, AuthService auth)
        {
            _database = database;
            _auth = auth;
            SubmitCommand = new Command(async () => await SubmitAsync());
        }

        private string _restaurantName = string.Empty;
        public string RestaurantName
        {
            get => _restaurantName;
            set => SetProperty(ref _restaurantName, value);
        }

        private string _location = string.Empty;
        public string Location
        {
            get => _location;
            set => SetProperty(ref _location, value);
        }

        private double _food = 5;
        public double Food
        {
            get => _food;
            set => SetProperty(ref _food, ToScore(value));
        }

        private double _service = 5;
        public double Service
        {
            get => _service;
            set => SetProperty(ref _service, ToScore(value));
        }

        private double _price = 5;
        public double Price
        {
            get => _price;
            set => SetProperty(ref _price, ToScore(value));
        }

        public ICommand SubmitCommand { get; }

        private string? Validate()
        {
            string name = RestaurantName.Trim();
            string location = Location.Trim();

            if (name.Length < MinTextLength || name.Length > MaxTextLength)
                return $"שם המסעדה צריך להכיל {MinTextLength}-{MaxTextLength} תווים";

            if (location.Length < MinTextLength || location.Length > MaxTextLength)
                return $"המיקום צריך להכיל {MinTextLength}-{MaxTextLength} תווים";

            return null;
        }

        private async Task SubmitAsync()
        {
            ErrorMessage = Validate() ?? string.Empty;
            if (HasError)
                return;

            IsBusy = true;
            try
            {
                var restaurant = await _database.GetOrAddRestaurantAsync(RestaurantName.Trim(), Location.Trim());
                await _database.AddRatingAsync(new Rating
                {
                    RestaurantId = restaurant.Id,
                    UserId = _auth.CurrentUser?.Id,
                    Food = (int)Food,
                    Service = (int)Service,
                    Price = (int)Price,
                });

                await ShowMessageAsync("תודה!", $"הדירוג של \"{restaurant.Name}\" נשמר.");
                ResetForm();
                // A logged-in user goes back to the screen they came from (their own area);
                // a guest goes back to the home screen.
                await Shell.Current.GoToAsync(_auth.IsLoggedIn ? ".." : $"//{Routes.Home}");
            }
            catch (Exception ex)
            {
                ErrorMessage = "שמירת הדירוג נכשלה: " + ex.Message;
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void ResetForm()
        {
            RestaurantName = string.Empty;
            Location = string.Empty;
            Food = Service = Price = 5;
        }
    }
}
