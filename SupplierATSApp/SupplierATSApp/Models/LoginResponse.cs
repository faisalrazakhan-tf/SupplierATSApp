namespace SupplierATSApp.Models;

public class LoginResponse
{
    public string Token { get; set; }
    public UserMaster_OP User { get; set; }
}
