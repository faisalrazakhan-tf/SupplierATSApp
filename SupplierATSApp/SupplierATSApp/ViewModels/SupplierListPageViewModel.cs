using Acr.UserDialogs;
using CPMCD.Dotvanta.ApiCaller;
using SupplierATSApp.Models;

using SupplierATSApp.Services;
using SupplierATSApp.Services.Interface;
using SupplierATSApp.ViewModels.Base;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading.Tasks;
using static SupplierATSApp.Services.ApiServices;

namespace SupplierATSApp.ViewModels
{
    public class SupplierListPageViewModel : ViewModelBase
    {
        private readonly IApiService _apiservice;
        private readonly IUserDialogs _userDialogs;
        private readonly ApiCallerService _apic;

        ///////////////////////////////////////////////
        //Toggle Status
        private string _ToggleIcon;
        public string ToggleIcon
        {
            get => _ToggleIcon;
            set => SetProperty(ref _ToggleIcon, value);
        }
        private bool _ToggleVisable;
        public bool ToggleVisable
        {
            get => _ToggleVisable;
            set => SetProperty(ref _ToggleVisable, value);
        }
        public DelegateCommand ToggleCommand { get; set; }
        ///////////////////////////////////////////////
        public DelegateCommand<SupplierDto_OP> ListTappedCommand { get; set; }
        public List<SupplierDto_OP> Supplierslst { get; set; }
        private ObservableCollection<SupplierDto_OP> _filteredSupplier = new();
        public ObservableCollection<SupplierDto_OP> FilteredSupplier
        {
            get => _filteredSupplier;
            set => SetProperty(ref _filteredSupplier, value);
        }
        ///////////////////////////////////////////////

        public DelegateCommand BackButtonCommand { get; set; }
        public DelegateCommand BulkApprove { get; set; }
        private string _Totalcount;
        public string TotalSupplierCount
        {
            get => _Totalcount;
            set => SetProperty(ref _Totalcount, value);
        }

        private string _SupplierName;
        public string SupplierName
        {
            get => _SupplierName;
            set
            {
                SetProperty(ref _SupplierName, value);
            }
        }
        public SupplierListPageViewModel(INavigationService navigationService, IUserDialogs userDialogs, ApiCallerService apic) : base(navigationService)
        {
            _userDialogs = userDialogs;
            _apiservice = new ApiServices();
            _apic = apic;

            ListTappedCommand = new DelegateCommand<SupplierDto_OP>(ListTappedCommandHandler);
            BackButtonCommand = new DelegateCommand(BackButtonCommandHandler);

            ToggleCommand = new DelegateCommand(OnToggleCommandHandle);

            ToggleIcon = "ic_down.png";
            RaisePropertyChanged(nameof(ToggleIcon));

            ToggleVisable = false;
            RaisePropertyChanged(nameof(ToggleVisable));
        }

        private async void OnToggleCommandHandle()
        {
            try
            {
                if(ToggleIcon == "ic_down.png")
                {
                    ToggleIcon = "ic_up.png";
                    ToggleVisable = true;
                    RaisePropertyChanged(nameof(ToggleIcon));
                    RaisePropertyChanged(nameof(ToggleVisable));
                }
                else
                {
                    ToggleIcon = "ic_down.png";
                    ToggleVisable = false;
                    RaisePropertyChanged(nameof(ToggleIcon));
                    RaisePropertyChanged(nameof(ToggleVisable));
                }
            }
            catch (Exception ex)
            {
                await _userDialogs.AlertAsync(ex.Message + ex.StackTrace, "OnToggleCommandHandle", "Ok");
            }
        }

        public async override void OnNavigatedTo(INavigationParameters parameters)
        {
            base.OnNavigatedTo(parameters);
            if (parameters.GetNavigationMode() == Prism.Navigation.NavigationMode.New || parameters.GetNavigationMode() == Prism.Navigation.NavigationMode.Back)
            {
                await ApiCaller();
            }
        }

        private async Task ApiCaller()
        {
            try
            {
                _userDialogs.ShowLoading("Loading...");

             var response = await _apic.GetAsync<ApiResponse<List<SupplierDto_OP>>>("GetSupplierDto", token: GlobalSetting.Instance.Token);

                if (response?.Data.Data == null)
                {
                    _userDialogs.Alert("No suppliers found", "Info", "Ok");
                    return;
                }

                Supplierslst = response?.Data.Data;

                FilteredSupplier = new ObservableCollection<SupplierDto_OP>(response?.Data.Data);
                SupplierName = FilteredSupplier.FirstOrDefault()?.SupplierName;

                TotalSupplierCount = $"{ Supplierslst.Count}";

                RaisePropertyChanged(nameof(SupplierName));
                RaisePropertyChanged(nameof(FilteredSupplier));
                RaisePropertyChanged(nameof(TotalSupplierCount));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");
                _userDialogs.Alert($"Error loading suppliers: {ex.Message}", "Error", "Ok");
            }
            finally
            {
                _userDialogs.HideLoading();
            }
        }

        private async void BackButtonCommandHandler()
        {
            try
            {
                await _navigationService.GoBackAsync();
            }
            catch (Exception ex)
            {
                _userDialogs.Alert(ex.Message + ex.StackTrace, "Error", "Ok");
            }
        }

        private async void ListTappedCommandHandler(SupplierDto_OP model)
        {
            try
            {
                if (model != null)
                {
                    //var AssetDataBySID = await _apiservice.GetAssetBySid(model.suppliers.SupplierId);
                    //var aa = JsonSerializer.Serialize(AssetDataBySID.Data);

                    var supplierModel = model as SupplierDto_OP;

                    var parameters = new NavigationParameters
                    {
                        { "SupplierData", supplierModel }
                    };
                    await _navigationService.NavigateAsync("ApprovalPurchaseAsstListLast", parameters);
                }
            }
            catch (Exception ex)
            {
                _userDialogs.Alert(ex.Message + ex.StackTrace, "Error", "Ok");
            }
        }
    }
}
