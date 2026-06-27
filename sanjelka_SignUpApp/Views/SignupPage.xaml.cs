using System.Text.RegularExpressions;

namespace sanjelka_SignUpApp.Views;

public partial class SignupPage : ContentPage
{
    public SignupPage()
    {
        InitializeComponent();
    }

    async void Signup_Clicked(
    object sender,
    EventArgs e)
    {

        ErrorLabel.IsVisible = false;

        string username =
        UsernameEntry.Text?.Trim();

        string email =
        EmailEntry.Text?.Trim();

        string password =
        PasswordEntry.Text;

        string confirm =
        ConfirmEntry.Text;

        if (
        string.IsNullOrWhiteSpace(username)
        ||
        string.IsNullOrWhiteSpace(email)
        ||
        string.IsNullOrWhiteSpace(password)
        ||
        string.IsNullOrWhiteSpace(confirm)
        )
        {
            ShowError(
            "All fields are required.");
            return;
        }

        if (
        !Regex.IsMatch(
        email,
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$")
        )
        {
            ShowError(
            "Enter valid email.");
            return;
        }

        if (password != confirm)
        {
            ShowError(
            "Passwords do not match.");
            return;
        }

        await Shell.Current.GoToAsync(

        $"profile?" +

        $"username={Uri.EscapeDataString(username)}" +

        $"&email={Uri.EscapeDataString(email)}"

        );

    }

    void ShowError(
    string msg)
    {
        ErrorLabel.Text = msg;

        ErrorLabel.IsVisible = true;
    }

}