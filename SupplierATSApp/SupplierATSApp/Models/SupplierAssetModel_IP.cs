namespace SupplierATSApp.Models;

public class SupplierAssetModel_IP
{
    public int ProductId { get; set; }
    public string AssetNumber { get; set; }
    public string Description { get; set; }
    public string PartNumber { get; set; }
    public string ServicePartNumber { get; set; }
    public string Model { get; set; }
    public DateTime PutToUseDate { get; set; }
    public string Remark { get; set; }
    public int CreatedBy { get; set; }
}
