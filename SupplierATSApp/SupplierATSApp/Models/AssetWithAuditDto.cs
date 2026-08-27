namespace SupplierATSApp.Models;

public class AssetWithAuditDto : BindableBase
{
    public int AssetId { get; set; }
    public string AssetNumber { get; set; }
    public int ProductId { get; set; }
    public string ProductCode { get; set; }
    public string ProductName { get; set; }
    public string PartNumber { get; set; }
    public string ServicePartNumber { get; set; }
    public string Description { get; set; }
    // Audit
    public int AuditID { get; set; }
    public string Asset_Exist { get; set; }
    public string Asset_in_Use { get; set; }
    public string Asset_plate_Avaiable { get; set; }
    public string Asset_plate_Attached { get; set; }
    public string SupplierRemark { get; set; }
    public string CapturedImage { get; set; }
    public int AuditedBy { get; set; }
    public DateTime? AuditedDate { get; set; }
    public int ReturnStatus { get; set; }
    public int FinanceVerificationStatus { get; set; }
    public int PUDVerificationStatus { get; set; }
    public string ProductCodeName { get => $"{ProductCode} - {ProductName}"; set { } }

    private bool _isExpanded;
    public bool IsExpanded { get => _isExpanded; set => SetProperty(ref _isExpanded, value); }

    private string _toggleIcon = "ic_down.png";
    public string ToggleIcon { get => _toggleIcon; set => SetProperty(ref _toggleIcon, value); }

    private bool _isSelected;
    public bool IsSelected { get => _isSelected; set => SetProperty(ref _isSelected, value); }

    public string VerificationText => PUDVerificationStatus switch
    {
        3 => "Pending with TKM Purchase",
        2 => "Rejected by TKM Purchase",
        1 => FinanceVerificationStatus switch
        {
            3 => "Confirmed by TKM Purchase",
            1 => "Confirmed by TKM Finance",
            2 => "Rejected by TKM Finance",
            _ => "Confirmed by TKM Purchase"
        },
        _ => "Unknown"
    };

    public Color VerificationColor => PUDVerificationStatus switch
    {
        3 => Color.FromArgb("#FACC15"), // Yellow
        2 => Color.FromArgb("#EF4444"), // Red
        1 => FinanceVerificationStatus switch
        {
            3 => Color.FromArgb("#22C55E"), // GREEN (Finance Pending)
            1 => Color.FromArgb("#3B82F6"), // Blue
            2 => Color.FromArgb("#8B5CF6"), // Purple
            _ => Color.FromArgb("#22C55E")
        },
        _ => Colors.Gray
    };
}
