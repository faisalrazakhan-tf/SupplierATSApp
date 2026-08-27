using Acr.UserDialogs;
using Newtonsoft.Json;
using SupplierATSApp.Models;
using SupplierATSApp.Services.Interface;
using SupplierATSApp.ViewModels.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplierATSApp.ViewModels
{
    public class ProfilePageViewModel : ViewModelBase
    {
        private readonly IApiService _apiservice;
        private readonly IUserDialogs _userDialog;
        public ProfilePageViewModel(INavigationService navigationService, IApiService apiservice, IUserDialogs userDialogs) : base(navigationService)
        {
            _apiservice = apiservice;
            _userDialog = userDialogs;
            _userDialog.AlertAsync("Under mantaince", "Info", "OK");
        }
    }
}
