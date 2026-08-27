namespace SupplierATSApp.Models;

public class HomePageItemModel_OP
{
    public string MenuItem { get; set; }
    public string Description { get; set; }
    public string ImageString { get; set; }
    public Color backgroundcolor { get; set; }
    public HomePageItemModel_OP()
    {
        MenuItem = Description = ImageString = string.Empty;
        backgroundcolor = Color.Parse("#F5F5F5");
    }

}
