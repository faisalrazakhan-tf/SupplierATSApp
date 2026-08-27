using SupplierATSApp.Models;
using SupplierATSApp.ViewModels.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplierATSApp.ViewModels
{
    public class ApprovalPurchaseAsstListViewModel : ViewModelBase
    {
        public DelegateCommand<AssetAuditDetails_OP> ListTappedCommand { get; set; }
        public DelegateCommand BackButtonCommand { get; set; }
        public List<AssetAuditDetails_OP> AssetAuditlist { get; set; }
        public string Totalcount { get; set; }
        public ApprovalPurchaseAsstListViewModel(INavigationService navigationService) : base(navigationService)
        {
            ListTappedCommand = new DelegateCommand<AssetAuditDetails_OP>(ListTappedCommandHandler);
            BackButtonCommand = new DelegateCommand(BackButtonCommandHandler);
        }

        public override void OnNavigatedTo(INavigationParameters parameters)
        {
            base.OnNavigatedTo(parameters);
            if (parameters.GetNavigationMode() == Prism.Navigation.NavigationMode.New || parameters.GetNavigationMode() == Prism.Navigation.NavigationMode.Back)
            {
                LoadHomePageItems();
            }
        }

        private async void LoadHomePageItems()
        {
            try
            {
                AssetAuditlist = new List<AssetAuditDetails_OP>();

                AssetAuditlist.Add(new AssetAuditDetails_OP
                {
                    ID = 1,
                    AUDITNUMBER = "44101D002A",
                    AssetDescription = "Denso Kirloskar Industries Private Limited",
                    Statuscolor = Color.FromArgb("#45A83C"),
                });
                AssetAuditlist.Add(new AssetAuditDetails_OP
                {
                    ID = 1,
                    AUDITNUMBER = "44101D002A",
                    AssetDescription = "Denso Kirloskar Industries Private Limited",
                    Statuscolor = Color.FromArgb("#45A83C"),
                });
                AssetAuditlist.Add(new AssetAuditDetails_OP
                {
                    ID = 1,
                    AUDITNUMBER = "44101D002A",
                    AssetDescription = "Denso Kirloskar Industries Private Limited",
                    Statuscolor = Color.FromArgb("#EE2024"),
                });
                AssetAuditlist.Add(new AssetAuditDetails_OP
                {
                    ID = 1,
                    AUDITNUMBER = "44101D002A",
                    AssetDescription = "Denso Kirloskar Industries Private Limited",
                    Statuscolor = Color.FromArgb("#EE2024"),
                });

                Totalcount = AssetAuditlist.Count.ToString();
                RaisePropertyChanged(nameof(Totalcount));
                RaisePropertyChanged(nameof(AssetAuditlist));
            }
            catch (Exception ex)
            {
                // await _dialogs.AlertAsync(ex.Message, "Error", "Ok");
            }
        }

        private async void ListTappedCommandHandler(AssetAuditDetails_OP oP)
        {
            try
            {
                if (oP != null)
                {
                    var parameters = new NavigationParameters
                    {
                        { "AuditModel", oP }
                    };
                }
            }
            catch (Exception ex)
            {

            }
        }

        private async void BackButtonCommandHandler()
        {
            await _navigationService.GoBackAsync();
        }
    }
}
