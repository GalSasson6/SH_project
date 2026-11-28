using System.Windows.Input;
using Myrestaurant.Service;

namespace Myrestaurant.ViewModel
{
    /// <summary>Login screen: username + password, then on to the preferences screen.</summary>
    public class LoginViewModel : BaseViewModel
    {
        private readonly AuthService _auth;

        public LoginViewModel(AuthService auth)
        {
            _auth = auth;
            LoginCommand = new Command(async () => await LoginAsync());
        }

        private string _username = string.Empty;
        public string Username
        {
            get => _username;
            set => SetProperty(ref _username, value);
        }

        private string _password = string.Empty;
        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        public ICommand LoginCommand { get; }

        private async Task LoginAsync()
        {
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrEmpty(Password))
            {
                ErrorMessage = "יש להזין שם משתמש וסיסמה";
                return;
            }

            ErrorMessage = string.Empty;
            IsBusy = true;
            try
            {
                if (!await _auth.LoginAsync(Username, Password))
                {
                    ErrorMessage = "שם משתמש או סיסמה שגויים";
                    return;
                }

                Password = string.Empty;
                await Shell.Current.GoToAsync(Routes.Preferences);
            }
            catch (Exception ex)
            {
                ErrorMessage = "ההתחברות נכשלה: " + ex.Message;
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
