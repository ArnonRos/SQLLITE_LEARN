using Models;
using Services;
using System.Windows.Input;

namespace ViewModels
{
    public class RegisterViewModel : BaseViewModel
    {
        private readonly IDatabaseService _databaseService;

        private string _username = string.Empty;
        private string _password = string.Empty;
        private string _confirmPassword = string.Empty;

        public string Username
        {
            get => _username;
            set
            {
                if (_username != value)
                {
                    _username = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Password
        {
            get => _password;
            set
            {
                if (_password != value)
                {
                    _password = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsPasswordMatch));
                }
            }
        }

        public string ConfirmPassword
        {
            get => _confirmPassword;
            set
            {
                if (_confirmPassword != value)
                {
                    _confirmPassword = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsPasswordMatch));
                }
            }
        }

        public bool IsPasswordMatch => !string.IsNullOrEmpty(Password) && Password == ConfirmPassword;

        public ICommand RegisterCommand { get; }

        public RegisterViewModel(IDatabaseService databaseService)
        {
            _databaseService = databaseService;
            Title = "הרשמה";

            RegisterCommand = new Command(async () => await RegisterAsync());
        }

        private async Task RegisterAsync()
        {
            if (IsLoading) return;

            if (string.IsNullOrWhiteSpace(Username) ||
                string.IsNullOrWhiteSpace(Password) ||
                string.IsNullOrWhiteSpace(ConfirmPassword))
            {
                await ShowAlertAsync("שגיאה", "יש למלא את כל השדות", "אישור");
                return;
            }

            if (Password != ConfirmPassword)
            {
                await ShowAlertAsync("שגיאה", "הסיסמה ואימות הסיסמה אינם זהים", "אישור");
                return;
            }

            try
            {
                IsLoading = true;

                bool usernameTaken = await _databaseService.DoesUserExistAsync(Username.Trim());
                if (usernameTaken)
                {
                    await ShowAlertAsync("שם משתמש תפוס", "שם המשתמש כבר קיים במערכת, נא לבחור שם אחר", "אישור");
                    return;
                }

                var newUser = new User
                {
                    Username = Username.Trim(),
                    UserPassword = Password
                };

                bool isSuccess = await _databaseService.RegisterUserAsync(newUser);

                if (isSuccess)
                {
                    await ShowAlertAsync("הצלחה", "החשבון נוצר בהצלחה! כעת ניתן להתחבר", "אישור");
                    await Shell.Current.GoToAsync("LoginPage");
                }
                else
                {
                    await ShowAlertAsync("שגיאה", "ההרשמה נכשלה, נסו שוב", "אישור");
                }
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}
