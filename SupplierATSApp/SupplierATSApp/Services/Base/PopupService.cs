using CommunityToolkit.Maui.Views;
using SupplierATSApp.Services.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplierATSApp.Services.Base
{
    public class PopupService : IPopupService
    {
        public async Task<object> ShowPopupAsync(Popup popup)
        {
            var page = Application.Current?.MainPage;

            if (page == null)
                return null;

            return await page.ShowPopupAsync(popup);
        }
    }
}
