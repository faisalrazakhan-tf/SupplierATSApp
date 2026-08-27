using SupplierATSApp.Models;

namespace SupplierATSApp.Views;

public partial class ReportPage : ContentPage
{
	public ReportPage()
	{
		InitializeComponent();
	}

    private void dropDownPending_Clicked(object sender, EventArgs e)
    {
        try
        {
            var imageButton = (ImageButton)sender;
            var parent = (Grid)imageButton.Parent;
            var contentFrame = (Frame)parent.FindByName("contentFrame");
            var dataTemplate = (sender as VisualElement)?.BindingContext as ReportModel;

            if (dataTemplate != null)
            {
                dataTemplate.IsExpanded = !dataTemplate.IsExpanded;

                contentFrame.IsVisible = !contentFrame.IsVisible;

                // Animate the rotation
                var rotation = dataTemplate.IsExpanded ? 180 : 0;
                imageButton.RotateTo(rotation, 250, Easing.CubicInOut);
            }
        }
        catch (Exception ex)
        {
            DisplayAlert("Error", ex.Message + ex.InnerException, "OK");
        }
    }

    private void dropDownC_Clicked(object sender, EventArgs e)
    {
        try
        {
            var imageButton = (ImageButton)sender;
            var parent = (Grid)imageButton.Parent;
            var contentFrame = (Frame)parent.FindByName("contentFramem");
            var dataTemplate = (sender as VisualElement)?.BindingContext as ReportModel;

            if (dataTemplate != null)
            {
                dataTemplate.IsExpanded = !dataTemplate.IsExpanded;

                contentFrame.IsVisible = !contentFrame.IsVisible;

                // Animate the rotation
                var rotation = dataTemplate.IsExpanded ? 180 : 0;
                imageButton.RotateTo(rotation, 250, Easing.CubicInOut);
            }
        }
        catch (Exception ex)
        {
            DisplayAlert("Error", ex.Message + ex.InnerException, "OK");
        }
    }
}
