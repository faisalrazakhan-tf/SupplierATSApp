using SupplierATSApp.Models;

namespace SupplierATSApp.Views;

public partial class ApprovalPurchaseAsstListLast : ContentPage
{
	public ApprovalPurchaseAsstListLast()
	{
		InitializeComponent();
	}

    //private async void dropDownC_Clicked(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        var imageButton = sender as ImageButton;
    //        if (imageButton == null)
    //            return;

    //        // Get binding context
    //        var dataContext = imageButton.BindingContext as ReportModel;
    //        if (dataContext == null)
    //            return;

    //        // Traverse visual tree safely
    //        Element parent = imageButton.Parent;
    //        while (parent != null && parent is not Border)
    //        {
    //            parent = parent.Parent;
    //        }

    //        if (parent is not Border rootBorder)
    //            return;

    //        // Find expandable content
    //        var contentFrame = rootBorder.FindByName<StackLayout>("contentFramem");
    //        if (contentFrame == null)
    //            return;

    //        // Toggle state
    //        dataContext.IsExpanded = !dataContext.IsExpanded;
    //        contentFrame.IsVisible = dataContext.IsExpanded;

    //        // Rotate arrow
    //        await imageButton.RotateTo(
    //            dataContext.IsExpanded ? 180 : 0,
    //            250,
    //            Easing.CubicInOut);
    //    }
    //    catch (Exception ex)
    //    {
    //        await DisplayAlert("Error", ex.Message, "OK");
    //    }
    //}

}
