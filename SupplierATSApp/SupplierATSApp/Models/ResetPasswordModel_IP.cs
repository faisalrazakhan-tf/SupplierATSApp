namespace SupplierATSApp.Models;

public class ResetPasswordModel_IP
{
    public string UserId { get; set; }
    public string CurrentPassword { get; set; }
    public string NewPassword { get; set; }

    public ResetPasswordModel_IP()
    {
        UserId = CurrentPassword = NewPassword = string.Empty;
    }
}
