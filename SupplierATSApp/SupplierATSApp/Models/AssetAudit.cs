namespace SupplierATSApp.Models;

public class AssetAudit : BindableBase
{
    public int AuditID { get; set; }
    public int AssetID { get; set; }
    public string AssetNo { get; set; }
    public string Asset_Exist { get; set; }
    public string Asset_in_Use { get; set; }
    public string Asset_plate_Avaiable { get; set; }
    public string Asset_plate_Attached { get; set; }
    public string Remark { get; set; }
    public string CapturedImage { get; set; }
    public DateTime AuditedDate { get; set; }
    public string ProgressStatus { get; set; }
    public int AuditedBy { get; set; }
    private bool _isExpanded;

    public bool IsExpanded
    {
        get => _isExpanded;
        set => SetProperty(ref _isExpanded, value);
    }

    public string ToggleImage => IsExpanded ? "up.png" : "down.png";


    ////////////other
    public string ProductCode { get; set; }
    public string PartNumber { get; set; }
    public string ServicePartNumber { get; set; }
    public string Description { get; set; }
    public ImageSource CapturedImageSource { get; internal set; }
    public string SupplierRemark { get; set; }
}
