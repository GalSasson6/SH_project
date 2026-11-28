using System.Text.RegularExpressions;
using System.Windows.Input;
using Myrestaurant.Service;

namespace Myrestaurant.ViewModel
{
    /// <summary>Register screen: username + password, then back to the home screen.</summary>
    public partial class RegisterViewModel : BaseViewModel
    {
        public const int MinUsernameLength = 3;
        public const int MaxUsernameLength = 20;
        public const int MinPasswordLength = 6;

        private readonly AuthService _auth;

        public RegisterViewModel(AuthService auth)
        {
            _auth = auth;
            SubmitCommand = new Command(async () => await SubmitAsync());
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

        public ICommand SubmitCommand { get; }

        /// <summary>Validation before touching the database. Returns an error message or null.</summary>
        private string? Validate()
        {
            string username = Username.Trim();

            if (username.Length < MinUsernameLength || username.Length > MaxUsernameLength)
                return $"שם המשתמש צריך להכיל {MinUsernameLength}-{MaxUsernameLength} תווים";

            if (!UsernameRegex().IsMatch(username))
                return "שם המשתמש יכול להכיל רק אותיות, ספרות ו-_";

            if (Password.Length < MinPasswordLength)
                return $"הסיסמה צריכה להכיל לפחות {MinPasswordLength} תווים";

            if (!Password.Any(char.IsLetter) || !Password.Any(char.IsDigit))
                return "הסיסמה צריכה להכיל לפחות אות אחת וספרה אחת";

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
                string? error = await _auth.RegisterAsync(Username, Password);
                if (error != null)
                {
                    ErrorMessage = error;
                    return;
                }

                await ShowMessageAsync("נרשמת בהצלחה!", $"שלום {Username.Trim()}, עכשיו אפשר להתחבר.");
                Username = string.Empty;
                Password = string.Empty;
                await Shell.Current.GoToAsync($"//{Routes.Home}");
            }
            catch (Exception ex)
            {
                ErrorMessage = "ההרשמה נכשלה: " + ex.Message;
            }
            finally
            {
                IsBusy = false;
            }
        }

        // Letters (Hebrew or English), digits and underscore only.
        [GeneratedRegex(@"^[\p{L}\d_]+$")]
        private static partial Regex UsernameRegex();
    }
}
