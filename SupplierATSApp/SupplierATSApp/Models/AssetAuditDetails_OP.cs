namespace SupplierATSApp.Models;

public class AssetAuditDetails_OP
{
    public int ID { get; set; }
    public string AUDITNUMBER { get; set; }
    public Color Statuscolor { get; set; }
    public string InternalAUDITNUMBER { get; set; }
    public string AssettagNumber { get; set; }
    public string ProductCode { get; set; }
    public string PartNo { get; set; }
    public string Servicepartno { get; set; }
    public string AssetDescription { get; set; }

    public AssetAuditDetails_OP()
    {
        AUDITNUMBER = PartNo = AssetDescription = Servicepartno = ProductCode = AssettagNumber = InternalAUDITNUMBER = string.Empty;

    }
}
