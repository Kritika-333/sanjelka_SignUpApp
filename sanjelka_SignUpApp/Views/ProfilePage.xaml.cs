namespace sanjelka_SignUpApp.Views;

[QueryProperty(
nameof(Username),
"username")]

[QueryProperty(
nameof(Email),
"email")]

public partial class ProfilePage
: ContentPage
{

    string username;

    public string Username
    {
        get => username;

        set
        {
            username =
            Uri.UnescapeDataString(value);

            OnPropertyChanged();
        }
    }

    string email;

    public string Email
    {
        get => email;

        set
        {
            email =
            Uri.UnescapeDataString(value);

            OnPropertyChanged();
        }
    }

    public ProfilePage()
    {
        InitializeComponent();

        BindingContext = this;
    }

    async void Signout_Clicked(
    object sender,
    EventArgs e)
    {
        await Shell.Current.GoToAsync("//signup");
    }

}