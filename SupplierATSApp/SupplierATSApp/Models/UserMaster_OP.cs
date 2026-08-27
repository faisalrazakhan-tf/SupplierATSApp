using Newtonsoft.Json;

namespace SupplierATSApp.Models;

public class UserMaster_OP
{
    public int UserId { get; set; }
    public string UserName { get; set; }
    public int RoleId { get; set; }
    public int SupplierId { get; set; }

    [JsonConverter(typeof(SupplierNameConverter))]
    public string SupplierName { get; set; }

    public string Token { get; set; }

    public UserMaster_OP()
    {
        UserName = string.Empty;
        RoleId = 0;
        SupplierId = 0;
        SupplierName = string.Empty;
        Token = string.Empty;
    }
}
