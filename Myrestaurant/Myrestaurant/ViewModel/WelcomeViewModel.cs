using System.Windows.Input;

namespace Myrestaurant.ViewModel
{
    /// <summary>Welcome screen: one button that leads to the home screen.</summary>
    public class WelcomeViewModel : BaseViewModel
    {
        public WelcomeViewModel()
        {
            StartCommand = new Command(async () => await Shell.Current.GoToAsync($"//{Routes.Home}"));
        }

        public ICommand StartCommand { get; }
    }
}
