namespace SupplierATSApp.Models;

public class AssetAuditDetail_IP
{
    public int AssetId { get; set; }
    public int SupplierId { get; set; }
    public string RackNumber { get; set; }
    public string SubSupplierCode { get; set; }
    public string SubSuppilerName { get; set; }
    public string Asset_Exist { get; set; }
    public string Asset_in_Use { get; set; }
    public string Asset_plate_Avaiable { get; set; }
    public string Asset_plate_Attached { get; set; }
    public string SupplierRemark { get; set; }
    public string CapturedImage { get; set; }
    public int AuditedBy { get; set; }
    public string ProgressStatus { get; set; }
    public string AssetLength { get; set; }
    public string AssetHeight { get; set; }
    public string AssetWidth { get; set; }
    public string AssetWeight { get; set; }
}
