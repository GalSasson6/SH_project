using System.Collections.ObjectModel;
using System.Windows.Input;
using Myrestaurant.Model;
using Myrestaurant.Service;

namespace Myrestaurant.ViewModel
{
    /// <summary>
    /// "My ratings" screen (logged-in users only): every rating the user gave,
    /// newest first, with the option to delete one.
    /// </summary>
    public class HistoryViewModel : BaseViewModel
    {
        private readonly DatabaseService _database;
        private readonly AuthService _auth;

        public HistoryViewModel(DatabaseService database, AuthService auth)
        {
            _database = database;
            _auth = auth;
            DeleteCommand = new Command<RatingHistoryItem>(async item => await DeleteAsync(item));
            AddRatingCommand = new Command(async () => await Shell.Current.GoToAsync(Routes.AddRating));
        }

        public ObservableCollection<RatingHistoryItem> Ratings { get; } = new();

        private bool _isEmpty;
        /// <summary>True when the user has not rated anything yet.</summary>
        public bool IsEmpty
        {
            get => _isEmpty;
            set => SetProperty(ref _isEmpty, value);
        }

        private string _summary = string.Empty;
        public string Summary
        {
            get => _summary;
            set => SetProperty(ref _summary, value);
        }

        public ICommand DeleteCommand { get; }

        public ICommand AddRatingCommand { get; }

        /// <summary>Called by the page each time it appears, so the list is always up to date.</summary>
        public async Task OnAppearingAsync()
        {
            if (_auth.CurrentUser == null)
            {
                await Shell.Current.GoToAsync($"//{Routes.Home}");
                return;
            }
            await LoadAsync(_auth.CurrentUser.Id);
        }

        private async Task LoadAsync(int userId)
        {
            IsBusy = true;
            ErrorMessage = string.Empty;
            try
            {
                var items = await _database.GetRatingsByUserAsync(userId);
                Ratings.Clear();
                foreach (var item in items)
                    Ratings.Add(item);
                UpdateSummary();
            }
            catch (Exception ex)
            {
                ErrorMessage = "טעינת ההיסטוריה נכשלה: " + ex.Message;
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task DeleteAsync(RatingHistoryItem? item)
        {
            if (item == null || _auth.CurrentUser == null)
                return;

            bool confirm = await Shell.Current.DisplayAlertAsync(
                "מחיקת דירוג", $"למחוק את הדירוג של \"{item.RestaurantName}\"?", "מחיקה", "ביטול");
            if (!confirm)
                return;

            try
            {
                if (await _database.DeleteRatingAsync(item.RatingId, _auth.CurrentUser.Id))
                {
                    Ratings.Remove(item);
                    UpdateSummary();
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = "המחיקה נכשלה: " + ex.Message;
            }
        }

        private void UpdateSummary()
        {
            IsEmpty = Ratings.Count == 0;
            Summary = Ratings.Count == 1 ? "דירגת מסעדה אחת" : $"דירגת {Ratings.Count} מסעדות";
        }
    }
}
