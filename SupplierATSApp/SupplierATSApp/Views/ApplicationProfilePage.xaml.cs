using CommunityToolkit.Maui.Views;
using SupplierATSApp.Helpers;

namespace SupplierATSApp.Views;

public partial class ApplicationProfilePage : ContentPage
{
	public ApplicationProfilePage()
	{
		InitializeComponent();
	}

    private async void ProfileButton_Clicked(object sender, EventArgs e)
    {
        try
        {
            var popup = new ProfilePopup();
            var result = await this.ShowPopupAsync(popup);
        }
        catch (Exception ex)
        {
           await DisplayAlert("Error", ex.Message + ex.InnerException, "OK");
        }
    }
}
