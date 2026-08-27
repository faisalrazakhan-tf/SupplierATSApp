namespace SupplierATSApp.Models;

public class AssetAuditResponse
{
    public List<Asset> Assets { get; set; }
    public List<AssetAudit> Audits { get; set; }
}
