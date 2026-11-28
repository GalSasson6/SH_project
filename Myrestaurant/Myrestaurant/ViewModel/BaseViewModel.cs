using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Myrestaurant.ViewModel
{
    /// <summary>
    /// Base class for every ViewModel: tells the screen when a property changed
    /// (INotifyPropertyChanged) and holds the shared IsBusy / ErrorMessage state.
    /// </summary>
    public abstract class BaseViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        /// <summary>Sets the field and raises PropertyChanged only if the value really changed.</summary>
        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
                return false;

            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        private bool _isBusy;
        /// <summary>True while a database action runs (shows a spinner, blocks double clicks).</summary>
        public bool IsBusy
        {
            get => _isBusy;
            set
            {
                if (SetProperty(ref _isBusy, value))
                    OnPropertyChanged(nameof(IsNotBusy));
            }
        }

        public bool IsNotBusy => !IsBusy;

        private string _errorMessage = string.Empty;
        /// <summary>Validation / error text shown in red on the screen. Empty = no error.</summary>
        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                if (SetProperty(ref _errorMessage, value))
                    OnPropertyChanged(nameof(HasError));
            }
        }

        public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

        /// <summary>Rounds a slider value to a whole score between 1 and 10.</summary>
        protected static double ToScore(double value) =>
            Math.Clamp(Math.Round(value), Model.Rating.MinScore, Model.Rating.MaxScore);

        protected static Task ShowMessageAsync(string title, string message) =>
            Shell.Current.DisplayAlertAsync(title, message, "אישור");
    }
}
