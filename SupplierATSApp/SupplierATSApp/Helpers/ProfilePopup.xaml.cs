using CommunityToolkit.Maui.Views;
using SupplierATSApp.Models;
using SupplierATSApp.Services.Interface;
using SupplierATSApp.Views;

namespace SupplierATSApp.Helpers;
[Preserve(AllMembers = true)]
public partial class ProfilePopup : Popup
{
    private readonly INavigationService? nav;
    private Location_OP? loc;

    public static readonly BindableProperty LocationProperty =
        BindableProperty.Create(nameof(Location), typeof(string), typeof(ProfilePopup), string.Empty);

    public string Location
    {
        get => (string)GetValue(LocationProperty);
        set => SetValue(LocationProperty, value);
    }

    public ProfilePopup()
    {
        InitializeComponent();

        nav = Application.Current?
            .Handler?
            .MauiContext?
            .Services
            .GetService(typeof(INavigationService)) as INavigationService;

        BindingContext = this;
    }

    public ProfilePopup(Location_OP loc) : this()
    {
        this.loc = loc;
        Location = loc?.SupplierAddress ?? string.Empty;
    }

    private void LogoutClick(object sender, EventArgs e)
    {
        nav?.GoBackToRootAsync();
        Close();
    }

    private void HomePageClick(object sender, EventArgs e)
    {
        nav?.NavigateAsync(nameof(ProfilePage));
        Close();
    }
}
