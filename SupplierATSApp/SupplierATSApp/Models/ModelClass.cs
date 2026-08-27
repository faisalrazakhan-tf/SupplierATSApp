namespace SupplierATSApp.Models;
public class ModelClass { /*...*/ }
public class ReportDropModel
{
    public int ID { get; set; }
    public string Dropdownlist { get; set; }
}
public sealed class PurchaseAssetDto
{
    public int AssetId { get; set; }
    public string AssetCode { get; set; } = null!;
    public string IsAuditedThisYear { get; set; }
    public int? PUDVerificationStatus { get; set; }
    public bool ApprovedForReturn { get; set; }
}
