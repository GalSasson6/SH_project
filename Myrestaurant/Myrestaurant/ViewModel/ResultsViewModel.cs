using System.Collections.ObjectModel;
using System.Windows.Input;
using Myrestaurant.Model;
using Myrestaurant.Service;

namespace Myrestaurant.ViewModel
{
    /// <summary>
    /// The main results screen: the 10 restaurants that best fit the user's preferences.
    /// Receives the SearchCriteria from the preferences screen through Shell navigation.
    /// </summary>
    public class ResultsViewModel : BaseViewModel, IQueryAttributable
    {
        public const string CriteriaKey = "Criteria";

        private readonly RecommendationService _recommendations;
        private readonly AuthService _auth;
        private SearchCriteria? _criteria;

        public ResultsViewModel(RecommendationService recommendations, AuthService auth)
        {
            _recommendations = recommendations;
            _auth = auth;
            NewSearchCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
            LogoutCommand = new Command(async () => await LogoutAsync());
        }

        public ObservableCollection<RestaurantResult> Results { get; } = new();

        private string _title = string.Empty;
        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        private bool _isEmpty;
        /// <summary>True when the search finished and nothing matched.</summary>
        public bool IsEmpty
        {
            get => _isEmpty;
            set => SetProperty(ref _isEmpty, value);
        }

        public ICommand NewSearchCommand { get; }

        public ICommand LogoutCommand { get; }

        /// <summary>Shell calls this with the parameters passed to GoToAsync.</summary>
        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue(CriteriaKey, out var value) && value is SearchCriteria criteria)
            {
                _criteria = criteria;
                _ = LoadAsync();
            }
        }

        private async Task LoadAsync()
        {
            if (_criteria == null)
                return;

            IsBusy = true;
            IsEmpty = false;
            ErrorMessage = string.Empty;
            Title = $"המסעדות הכי מתאימות לך ב{_criteria.Location}";
            try
            {
                var top = await _recommendations.GetTopRestaurantsAsync(_criteria);
                Results.Clear();
                foreach (var r in top)
                    Results.Add(r);
                IsEmpty = Results.Count == 0;
            }
            catch (Exception ex)
            {
                ErrorMessage = "טעינת המסעדות נכשלה: " + ex.Message;
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task LogoutAsync()
        {
            _auth.Logout();
            await Shell.Current.GoToAsync($"//{Routes.Home}");
        }
    }
}
