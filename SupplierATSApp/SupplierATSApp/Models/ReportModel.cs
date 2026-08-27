namespace SupplierATSApp.Models;

public class ReportModel
{
    public int ID { get; set; }
    public string AUDITNUMBER { get; set; }
    public string ASSETTAGNUMBER { get; set; }
    public string PRODUCTCODE { get; set; }
    public string PARTNUMBER { get; set; }
    public string SERVICEPARTNUMBER { get; set; }
    public string ASSETDESCRIPTION { get; set; }
    public string ASSETEXITS { get; set; }
    public string ASSETINUSE { get; set; }
    public string ASSETPLATEAVILABE { get; set; }
    public string ASSETPLATATTACHED { get; set; }
    public string REMARKS { get; set; }
    public string AUDITIMAGE { get; set; }

    public bool IsExpanded { get; set; }
}
