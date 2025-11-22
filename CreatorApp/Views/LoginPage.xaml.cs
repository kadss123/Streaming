using CreatorApp.Services;

namespace CreatorApp.Views;

public partial class LoginPage : ContentPage
{
    private readonly AuthService _auth;
    public LoginPage(AuthService auth)
    {
        InitializeComponent();
        _auth = auth;
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        StatusLabel.IsVisible = false;
        var email = EmailEntry.Text ?? string.Empty;
        var senha = PasswordEntry.Text ?? string.Empty;

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(senha))
        {
            StatusLabel.Text = "Preencha email e senha";
            StatusLabel.IsVisible = true;
            return;
        }

        // disable button while authenticating
        ((Button)sender).IsEnabled = false;
        try
        {
            var ok = await _auth.LoginAsync(email, senha);
            if (ok)
            {
                // Navigate to main page
                await Shell.Current.GoToAsync("//MainPage");
            }
            else
            {
                StatusLabel.Text = _auth.LastError ?? "Credenciais inválidas";
                StatusLabel.IsVisible = true;
            }
        }
        finally
        {
            ((Button)sender).IsEnabled = true;
        }
    }
}
