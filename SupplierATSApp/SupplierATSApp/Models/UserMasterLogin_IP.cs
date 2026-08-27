namespace SupplierATSApp.Models;

public class UserMasterLogin_IP
{
    public string UserName { get; set; }
    public string Password { get; set; }
    public UserMasterLogin_IP()
    {
        UserName = Password = string.Empty;
    }
}
