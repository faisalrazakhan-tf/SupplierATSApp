using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SupplierATSApp.Models;

public class ProductCode : INotifyPropertyChanged
{
    public string Product { get; set; }
    public List<string> Assetlist { get; set; }
    public Color Statuscolor { get; set; }
    public bool IsEnable { get; set; }

    private bool _isSelected;
    public bool IsSelected
    {
        get => _isSelected;
        set { _isSelected = value; OnPropertyChanged(); }
    }

    public event PropertyChangedEventHandler PropertyChanged;
    void OnPropertyChanged([CallerMemberName] string n = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(n));
}
