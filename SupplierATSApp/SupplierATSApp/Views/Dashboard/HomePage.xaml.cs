using SupplierATSApp.Services.Interface;

namespace SupplierATSApp.Views.Dashboard;

public partial class HomePage : ContentPage
{
    private readonly IApiService _api;

    public HomePage()
    {
        InitializeComponent();
    }
}
