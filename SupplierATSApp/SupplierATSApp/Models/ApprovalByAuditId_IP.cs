namespace SupplierATSApp.Models;

public class ApprovalByAuditId_IP
{
    public int AuditID { get; set; }
    public int PUDVerificationStatus { get; set; }
    public int PUDVerificationDoneBy { get; set; }
    public string? PUDRemarks { get; set; }
    public int FinanceVerificationStatus { get; set; } = 3;
}
