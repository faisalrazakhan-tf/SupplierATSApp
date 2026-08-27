namespace SupplierATSApp.Models;

public class UpdateProfileModel_OP
{
    public int SupplierId { get; set; }
    public string PlantHeadName { get; set; }
    public string PlantHeadPhone { get; set; }
    public string PlantHeadEmail { get; set; }
    public string AssetPICName { get; set; }
    public string AssetPICPhone { get; set; }
    public string AssetPICEmail { get; set; }
    public string AssetSupervisorName { get; set; }
    public string AssetSupervisorPhone { get; set; }
    public string AssetSupervisorEmail { get; set; }
    public string SalesPICName { get; set; }
    public string SalesPICPhone { get; set; }
    public string SalesPICEmail { get; set; }
    public int CreatedBy { get; set; }
}
