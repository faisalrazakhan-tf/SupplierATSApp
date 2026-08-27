using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Maui.Views;

namespace SupplierATSApp.Services.Interface
{
    public interface IPopupService
    {
        Task<object> ShowPopupAsync(Popup popup);
    }
}
