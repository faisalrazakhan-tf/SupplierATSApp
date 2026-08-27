namespace SupplierATSApp.Models;

public class Asset
{
    public int AssetId { get; set; }
    public string AssetNumber { get; set; }
    public int ProductId { get; set; }
    public string PartNumber { get; set; }
    public string ServicePartNumber { get; set; }
    public string Description { get; set; }
    public string Remark { get; set; }
}
