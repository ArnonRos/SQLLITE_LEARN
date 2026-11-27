namespace PlaylistApp.Views;

public partial class WelcomePage : ContentPage
{
    public WelcomePage() => InitializeComponent();

    private async void OnLoginClicked(object s, EventArgs e) =>
        await Shell.Current.GoToAsync("LoginPage");

    private async void OnRegisterClicked(object s, EventArgs e) =>
        await Shell.Current.GoToAsync("RegisterPage");
}
