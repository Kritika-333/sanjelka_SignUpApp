using sanjelka_SignUpApp.Views;

namespace sanjelka_SignUpApp;

public partial class AppShell
: Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(
        "profile",

        typeof(ProfilePage));
    }
}