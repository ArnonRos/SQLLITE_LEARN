using Models;
using Services;
using System.Windows.Input;

namespace ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly IDatabaseService _databaseService;

        private string _username = string.Empty;
        private string _password = string.Empty;

        public string Username
        {
            get => _username;
            set
            {
                if (_username != value)
                {
                    _username = value;
                    OnPropertyChanged();
                    ((Command)LoginCommand).ChangeCanExecute();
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
                    ((Command)LoginCommand).ChangeCanExecute();
                }
            }
        }

        public ICommand LoginCommand { get; }
        public ICommand NavigateToRegisterCommand { get; }

        public LoginViewModel(IDatabaseService databaseService)
        {
            _databaseService = databaseService;
            Title = "התחברות למערכת";

            LoginCommand = new Command(async () => await OnLoginAsync(), CanLogin);
            NavigateToRegisterCommand = new Command(async () => await Shell.Current.GoToAsync("RegisterPage"));
        }

        private bool CanLogin() =>
            !IsLoading &&
            !string.IsNullOrWhiteSpace(Username) &&
            !string.IsNullOrWhiteSpace(Password);

        private async Task OnLoginAsync()
        {
            if (IsLoading) return;

            try
            {
                IsLoading = true;
                ((Command)LoginCommand).ChangeCanExecute();

                
                var user = await _databaseService.GetUserAsync(Username.Trim());

                if (user == null || user.UserPassword != Password)
                {
                    await ShowAlertAsync("שגיאה", "שם משתמש או סיסמה שגויים", "אישור");
                    return;
                }

                AppSession.CurrentUser = user;

                await Shell.Current.GoToAsync("//MainPage");
            }
            finally
            {
                IsLoading = false;
                ((Command)LoginCommand).ChangeCanExecute();
            }
        }
    }
}
