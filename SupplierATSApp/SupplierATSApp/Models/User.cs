namespace SupplierATSApp.Models;

public class User
{
    public int UserId { get; set; }
    public string UserName { get; set; }
    public string MailId { get; set; }
    public int RoleId { get; set; }
    public int SupplierId { get; set; }
    public string SupplierName { get; set; }
    public string SupplierAddress { get; set; }
    public DateTime? Last_Login { get; set; }
}
