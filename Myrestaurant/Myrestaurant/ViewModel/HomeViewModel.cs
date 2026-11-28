using System.Windows.Input;

namespace Myrestaurant.ViewModel
{
    /// <summary>Home screen with the three options: register, log in, add a rating.</summary>
    public class HomeViewModel : BaseViewModel
    {
        public HomeViewModel()
        {
            RegisterCommand = new Command(async () => await Shell.Current.GoToAsync(Routes.Register));
            LoginCommand = new Command(async () => await Shell.Current.GoToAsync(Routes.Login));
            AddRatingCommand = new Command(async () => await Shell.Current.GoToAsync(Routes.AddRating));
        }

        public ICommand RegisterCommand { get; }

        public ICommand LoginCommand { get; }

        public ICommand AddRatingCommand { get; }
    }
}
