using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SupplierATSApp.Models;

public class ProductCode_OP : INotifyPropertyChanged
{
    private string productCode;
    private string productName;

    public int ID { get; set; }

    public string ProductCode
    {
        get => productCode;
        set
        {
            if (productCode != value)
            {
                productCode = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Name));
            }
        }
    }

    public string ProductName
    {
        get => productName;
        set
        {
            if (productName != value)
            {
                productName = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Name));
            }
        }
    }

    public string Name => $"{ProductCode} - {ProductName}";

    public event PropertyChangedEventHandler PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
