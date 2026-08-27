using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SupplierATSApp.Models;

public class AssetCode : INotifyPropertyChanged
{
    public string Asset { get; set; }

    private bool _IsEnable;
    public bool IsEnable
    {
        get => _IsEnable;
        set
        {
            if (_IsEnable != value)
            {
                _IsEnable = value;
                OnPropertyChanged(nameof(IsEnable));
            }
        }
    }


    private Color _statuscolor;
    public Color Statuscolor
    {
        get => _statuscolor;
        set
        {
            if (_statuscolor != value)
            {
                _statuscolor = value;
                OnPropertyChanged(nameof(Statuscolor));
            }
        }
    }

    private bool _isSelected;
    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            if (_isSelected != value)
            {
                _isSelected = value;
                OnPropertyChanged();
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
