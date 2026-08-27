//using Acr.UserDialogs;
//using CPMCD.Dotvanta.ApiCaller;
//using Newtonsoft.Json;
//using SupplierATSApp.Models;

//using SupplierATSApp.Services;
//using SupplierATSApp.Services.Interface;
//using SupplierATSApp.ViewModels.Base;
//using SupplierATSApp.Views;
//using System.Collections.ObjectModel;
//using System.ComponentModel;
//using System.Runtime.CompilerServices;
//using static SupplierATSApp.Services.ApiServices;

//namespace SupplierATSApp.ViewModels
//{
//    public class AssetListPageViewModel : ViewModelBase
//    {
//        private readonly IUserDialogs _userDialog;
//        private readonly IApiService _api;

//        private readonly ApiCallerService _apiCaller;

//        public DelegateCommand<AssetCode> ListTappedCommand { get; set; }
//        public DelegateCommand BackButtonCommand { get; set; }
//        public DelegateCommand BulkVerifying { get; set; }
//        public List<AssetAuditDetails_OP> AssetAuditlist { get; set; }
//        public List<string> Assetlist { get; set; }
//        public List<AssetCode> AssetsCodes { get; set; }
//        public string Totalcount { get; set; }
//        private ObservableCollection<AssetCode> _filteredAssetCode = new();
//        public ObservableCollection<AssetCode> FilteredAssetCode
//        {
//            get => _filteredAssetCode;
//            set => SetProperty(ref _filteredAssetCode, value);
//        }
//        private string _searchText;
//        public string SearchText
//        {
//            get => _searchText;
//            set
//            {
//                if (SetProperty(ref _searchText, value))
//                {
//                    FilterAssetCode();
//                }
//            }
//        }

//        private bool _IsVisiable;
//        public bool IsVisiable
//        {
//            get => _IsVisiable;
//            set => SetProperty(ref _IsVisiable, value);
//        }

//        private bool _isAllSelected;
//        public bool IsAllSelected
//        {
//            get => _isAllSelected;
//            set
//            {
//                if (SetProperty(ref _isAllSelected, value))
//                {
//                    SelectAllPendingProducts(value);
//                }
//            }
//        }

//        private string _CountSelectAsset;
//        public string CountSelectAssets
//        {
//            get => _CountSelectAsset;
//            set => SetProperty(ref _CountSelectAsset, value);
//        }

//        private void SelectAllPendingProducts(bool isSelected)
//        {
//            foreach (var product in FilteredAssetCode)
//            {
//                // Red color: #EE2024
//                if (product.Statuscolor == Colors.Red)
//                {
//                    product.IsSelected = isSelected;

//                    CountSelectAssets = $"Select All ( {FilteredAssetCode.Count(x => x.IsSelected)})";
//                    RaisePropertyChanged(nameof(CountSelectAssets));
//                }
//            }
//        }
//        private void FilterAssetCode()
//        {
//            if (string.IsNullOrWhiteSpace(SearchText))
//            {
//                FilteredAssetCode = new ObservableCollection<AssetCode>(AssetsCodes ?? new List<AssetCode>());
//            }
//            else
//            {
//                var filtered = AssetsCodes?.Where(p => p.Asset != null && p.Asset.Contains(SearchText, StringComparison.OrdinalIgnoreCase)).ToList() ?? new List<AssetCode>();
//                FilteredAssetCode = new ObservableCollection<AssetCode>(filtered);
//            }
//            RaisePropertyChanged(nameof(FilteredAssetCode));
//        }

//        public AssetListPageViewModel(INavigationService navigationService, IUserDialogs userDialogs, ApiCallerService apiCallerService) : base(navigationService)
//        {
//            _userDialog = userDialogs;
//            _api = new ApiServices();
//            _apiCaller = apiCallerService;
//            ListTappedCommand = new DelegateCommand<AssetCode>(ListTappedCommandHandler);
//            BackButtonCommand = new DelegateCommand(BackButtonCommandHandler);
//            BulkVerifying = new DelegateCommand(OnBulkVerifying);

//            CountSelectAssets = $"Select All (0)";
//            RaisePropertyChanged(nameof(CountSelectAssets));

//        }

//        private async void OnBulkVerifying()
//        {
//            try
//            {
//                _userDialog.ShowLoading("Loading...");
//                var selectedPendingAssets = FilteredAssetCode.Where(x => x.IsSelected && x.Statuscolor == Colors.Red).ToList();
//                if (!selectedPendingAssets.Any())
//                {
//                    _userDialog.Alert("No pending assets selected.", "Info", "Ok");
//                    return;
//                }

//                var auditDetails = new List<AssetAuditDetail_IP>();

//                foreach (var assetDto in selectedPendingAssets)
//                {
//                    var assetNumber = assetDto.Asset;
//                    if (!string.IsNullOrEmpty(assetNumber) && assetNumber.Contains("/"))
//                    {
//                        assetNumber = Uri.EscapeDataString(assetNumber);
//                    }
//                    var assetDetailsResponse = await _apiCaller.GetAsync<ApiResponse<AssetDetails_OP>>($"GetAssetDetails/{assetNumber}", GlobalSetting.Instance.User.Token);
//                    //var assetDetailsResponse = await _api.GetAssetDetails(assetDto.Asset);

//                    var detail = new AssetAuditDetail_IP
//                    {
//                        AssetId = assetDetailsResponse.Data.Data.AssetID,
//                        SubSupplierCode = "-",
//                        SubSuppilerName = "-",
//                        Asset_Exist = "Yes",
//                        Asset_in_Use = "Yes",
//                        Asset_plate_Avaiable = "Yes",
//                        Asset_plate_Attached = "Yes",
//                        SupplierRemark = "Bulk verified",
//                        CapturedImage = "-",
//                        AuditedBy = GlobalSetting.Instance.User.UserId,
//                        ProgressStatus = "Completed",
//                    };

//                    auditDetails.Add(detail);
//                }
//                string path = "PostBulkAssetVerify";

//                var response = await _apiCaller.PostAsync<List<AssetAuditDetail_IP>, ApiResponse>(path, auditDetails, GlobalSetting.Instance.User.Token);
//                //var response1 = await _api.PostBulkAssetAuditData(auditDetails);

//                if (response != null && response.StatusCode == 200)
//                {
//                    _userDialog.Alert("Bulk asset audit submitted successfully.", "Success", "Ok");
//                    await RefreshData();
//                }
//                else
//                {
//                    _userDialog.Alert(response?.Message ?? "Bulk submission failed.", "Error", "Ok");
//                }
//            }
//            catch (Exception ex)
//            {
//                _userDialog.Alert(ex.Message + "\n" + ex.StackTrace, "Error", "Ok");
//            }
//            finally
//            {
//                _userDialog.HideLoading();
//            }
//        }

//        public int sid { get; set; }
//        public override void OnNavigatedTo(INavigationParameters parameters)
//        {
//            base.OnNavigatedTo(parameters);
//            if (parameters.GetNavigationMode() == Prism.Navigation.NavigationMode.New || parameters.GetNavigationMode() == Prism.Navigation.NavigationMode.Back)
//            {
//                RefreshData();
//                if (parameters.ContainsKey("AuditModel") && parameters["AuditModel"] is ProductCode model)
//                {
//                    if(parameters.ContainsKey("supplierId") && parameters["supplierId"] is int supplierId)
//                    {
//                        sid = supplierId;
//                        LoadAssetCode(model);
//                    }
//                }
//            }
//        }

//        private async void LoadAssetCode(ProductCode model)
//        {
//            try
//            {
//                _userDialog.ShowLoading("Loading...");
//                AssetsCodes = new List<AssetCode>();
//                foreach (var item in model.Assetlist)
//                {
//                    AssetsCodes.Add(new AssetCode
//                    {
//                        Asset = item,
//                        Statuscolor = Colors.Red
//                    });
//                }
//                Totalcount = AssetsCodes.Count.ToString();
//                RaisePropertyChanged(nameof(Totalcount));
//                RaisePropertyChanged(nameof(Assetlist));
//                RaisePropertyChanged(nameof(AssetsCodes));

//                await RefreshData();
//                FilterAssetCode();

//            }
//            catch (Exception ex)
//            {
//               await _userDialog.AlertAsync(ex.Message + ex.StackTrace, "Error", "Ok");
//            }
//            finally
//            {
//                _userDialog.HideLoading();
//            }
//        }
//        private async void ListTappedCommandHandler(AssetCode oP)
//        {
//            try
//            {
//                if (oP != null)
//                {
//                    var parameters = new NavigationParameters
//                    {
//                        { "AssetCode", oP },
//                        { "supplierId",  sid}
//                    };
//                    await _navigationService.NavigateAsync(nameof(AssetDetailsPage), parameters);
//                }
//            }
//            catch (Exception ex)
//            {

//            }
//        }

//        private async void BackButtonCommandHandler()
//        {
//            await _navigationService.GoBackAsync();
//        }

//        ///////////////////////////////////////////////////////////
//        private List<string> _auditedAssets = new List<string>();
//        private async Task RefreshData()
//        {
//            try
//            {
//                var result = await _apiCaller.GetAsync<ApiResponse<List<AuditedAssetStatus_OP>>>("GetAuditAsset", GlobalSetting.Instance.Token);
//                if (result?.StatusCode != 200 || result.Data == null)
//                    return;
//                // Fast lookup
//                var auditMap = result.Data.Data.GroupBy(x => x.AssetNumber).ToDictionary(x => x.Key, x => x.Last().PUDVerificationStatus);
//                foreach (var asset in AssetsCodes)
//                {
//                    if (!auditMap.TryGetValue(asset.Asset, out var pudStatus))
//                    {
//                        asset.Statuscolor = Colors.Red;
//                        asset.IsEnable = true;
//                        continue;
//                    }

//                    if (pudStatus == 2) // 🔥 Rejected
//                    {
//                        asset.Statuscolor = Colors.Red;
//                        asset.IsEnable = true;   // Re-audit allowed
//                    }
//                    else
//                    {
//                        asset.Statuscolor = Colors.Green;
//                        asset.IsEnable = false;  // Approved
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                _userDialog.Alert(ex.Message, "Error", "Ok");
//            }
//        }
//    }
//}

using Acr.UserDialogs;
using CPMCD.Dotvanta.ApiCaller;
using Newtonsoft.Json;
using SupplierATSApp.Models;
using SupplierATSApp.Services;
using SupplierATSApp.Services.Interface;
using SupplierATSApp.ViewModels.Base;
using SupplierATSApp.Views;
using System.Collections.ObjectModel;

namespace SupplierATSApp.ViewModels
{
    public class AssetListPageViewModel : ViewModelBase
    {
        #region Fields

        private readonly IUserDialogs _dialogs;
        private readonly ApiCallerService _apiCaller;

        private string _searchText = string.Empty;
        private string _totalCount = "0";
        private string _countSelectAssets = "Select All (0)";

        private bool _isAllSelected;
        private bool _isBusy;
        private bool _isVisible;

        #endregion

        #region Collections
        public ObservableCollection<AssetCode> AssetsCodes { get; } = new();
        public ObservableCollection<AssetCode> FilteredAssetCode { get; } = new();
        #endregion

        #region Properties

        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                    FilterAssetCode();
            }
        }

        public string Totalcount
        {
            get => _totalCount;
            private set => SetProperty(ref _totalCount, value);
        }

        public string CountSelectAssets
        {
            get => _countSelectAssets;
            private set => SetProperty(ref _countSelectAssets, value);
        }

        public bool IsAllSelected
        {
            get => _isAllSelected;
            set
            {
                if (SetProperty(ref _isAllSelected, value))
                    SelectAllPendingAssets(value);
            }
        }

        public bool IsVisiable
        {
            get => _isVisible;
            set => SetProperty(ref _isVisible, value);
        }

        public bool IsBusy
        {
            get => _isBusy;
            private set => SetProperty(ref _isBusy, value);
        }

        public int SupplierId { get; private set; }

        #endregion

        #region Commands

        public DelegateCommand<AssetCode> ListTappedCommand { get; }
        public DelegateCommand BackButtonCommand { get; }
        public DelegateCommand BulkVerifying { get; }

        #endregion

        #region Constructor
        public AssetListPageViewModel(INavigationService navigationService, IUserDialogs userDialogs, ApiCallerService apiCallerService) : base(navigationService)
        {
            _dialogs = userDialogs ?? throw new ArgumentNullException(nameof(userDialogs));
            _apiCaller = apiCallerService ?? throw new ArgumentNullException(nameof(apiCallerService));
            ListTappedCommand = new DelegateCommand<AssetCode>(async item => await OnAssetTappedAsync(item));
            BackButtonCommand = new DelegateCommand(async () => await _navigationService.GoBackAsync());
            BulkVerifying = new DelegateCommand(async () => await BulkVerifyAsync());
            UpdateSelectionCount();
        }
        #endregion

        #region Navigation

        public override async void OnNavigatedTo(INavigationParameters parameters)
        {
            base.OnNavigatedTo(parameters);

            try
            {
                var mode = parameters.GetNavigationMode();
                if (mode != Prism.Navigation.NavigationMode.New && mode != Prism.Navigation.NavigationMode.Back)
                    return;
                if (!parameters.ContainsKey("AuditModel"))
                    return;
                if (parameters["AuditModel"] is not ProductCode product)
                    return;
                if (parameters.ContainsKey("supplierId") && parameters["supplierId"] is int supplierId)
                    SupplierId = supplierId;
                else
                    SupplierId = GlobalSetting.Instance.User?.SupplierId ?? 0;

                await LoadAssetCodeAsync(product);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[AssetList] Navigation error: {ex}");
            }
        }

        #endregion

        #region Load Assets

        private async Task LoadAssetCodeAsync(ProductCode product)
        {
            if (IsBusy)
                return;

            try
            {
                IsBusy = true;
                RaisePropertyChanged(nameof(IsBusy));
                _dialogs.ShowLoading("Loading assets...");
                AssetsCodes.Clear();
                FilteredAssetCode.Clear();

                var assets = product.Assetlist ?? new List<string>();

                foreach (var asset in assets)
                {
                    if (string.IsNullOrWhiteSpace(asset))
                        continue;

                    AssetsCodes.Add(new AssetCode
                    {
                        Asset = asset,
                        Statuscolor = Colors.Red,
                        IsEnable = true,
                        IsSelected = false
                    });
                }
                Totalcount = AssetsCodes.Count.ToString();
                RaisePropertyChanged(nameof(Totalcount));
                FilterAssetCode();

                await RefreshAuditStatusAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[AssetList] Load error: {ex}");
                await _dialogs.AlertAsync(ex.Message,"Error","OK");
            }
            finally
            {
                _dialogs.HideLoading();
                IsBusy = false;
                RaisePropertyChanged(nameof(IsBusy));
            }
        }

        #endregion

        #region Search

        private void FilterAssetCode()
        {
            var search = SearchText?.Trim();
            IEnumerable<AssetCode> filtered;
            if (string.IsNullOrWhiteSpace(search))
                filtered = AssetsCodes;
            else
                filtered = AssetsCodes.Where(x => !string.IsNullOrWhiteSpace(x.Asset) && x.Asset.Contains(search, StringComparison.OrdinalIgnoreCase));

            FilteredAssetCode.Clear();

            foreach (var asset in filtered)
            {
                FilteredAssetCode.Add(asset);
            }

            UpdateSelectionCount();
        }

        #endregion

        #region Selection

        private void SelectAllPendingAssets(bool selected)
        {
            foreach (var asset in FilteredAssetCode)
            {
                if (asset.Statuscolor == Colors.Red && asset.IsEnable)
                {
                    asset.IsSelected = selected;
                }
            }
            UpdateSelectionCount();
        }

        private void UpdateSelectionCount()
        {
            var selected = FilteredAssetCode.Count( x => x.IsSelected);

            CountSelectAssets = $"Select All ({selected})";
            RaisePropertyChanged(nameof(CountSelectAssets));
            IsVisiable = selected > 0;
            RaisePropertyChanged(nameof(IsVisiable));
        }

        #endregion

        #region Bulk Verification

        private async Task BulkVerifyAsync()
        {
            if (IsBusy)
                return;

            try
            {
                var selectedAssets = FilteredAssetCode.Where(x => x.IsSelected && x.Statuscolor == Colors.Red && x.IsEnable).ToList();
                if (selectedAssets.Count == 0)
                {
                    await _dialogs.AlertAsync("Please select at least one pending asset.","Information","OK");
                    return;
                }
                IsBusy = true;
                RaisePropertyChanged(nameof(IsBusy));
                _dialogs.ShowLoading($"Verifying {selectedAssets.Count} asset(s)...");
                var user = GlobalSetting.Instance.User;
                if (user == null)
                    return;
                var token = GlobalSetting.Instance.Token;
                var auditDetails = new List<AssetAuditDetail_IP>();
                foreach (var asset in selectedAssets)
                {
                    if (string.IsNullOrWhiteSpace(asset.Asset))
                        continue;
                    var assetNumber = asset.Asset;
                    if (assetNumber.Contains("/"))
                        assetNumber = Uri.EscapeDataString(assetNumber);
                    var response = await _apiCaller.GetAsync<ApiResponse<AssetDetails_OP>>($"GetAssetDetails/{assetNumber}",token);
                    var details = response?.Data?.Data;

                    if (details == null)
                        continue;

                    auditDetails.Add(new AssetAuditDetail_IP
                    {
                        AssetId = details.AssetID,

                        SubSupplierCode = "-",
                        SubSuppilerName = "-",

                        Asset_Exist = "Yes",
                        Asset_in_Use = "Yes",
                        Asset_plate_Avaiable = "Yes",
                        Asset_plate_Attached = "Yes",

                        SupplierRemark = "Bulk verified",

                        CapturedImage = "-",

                        AuditedBy = user.UserId,

                        ProgressStatus = "Completed"
                    });
                }

                if (auditDetails.Count == 0)
                {
                    await _dialogs.AlertAsync("No valid assets were found.","Information","OK");
                    return;
                }
                var responseResult = await _apiCaller.PostAsync<List<AssetAuditDetail_IP>,ApiResponse>("PostBulkAssetVerify",auditDetails,token);
                if (responseResult?.StatusCode == 200)
                {
                    await _dialogs.AlertAsync("Bulk asset audit submitted successfully.","Success","OK");
                    IsAllSelected = false;
                    RaisePropertyChanged(nameof(IsAllSelected));
                    await RefreshAuditStatusAsync();
                }
                else
                {
                    await _dialogs.AlertAsync(responseResult?.Message ?? "Bulk submission failed." ,"Error","OK");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[AssetList] Bulk verification error: {ex}");
                await _dialogs.AlertAsync(ex.Message,"Error","OK");
            }
            finally
            {
                _dialogs.HideLoading();
                IsBusy = false;
                RaisePropertyChanged(nameof(IsBusy));
            }
        }

        #endregion

        #region Audit Status

        private async Task RefreshAuditStatusAsync()
        {
            try
            {
                var response = await _apiCaller.GetAsync<ApiResponse<List<AuditedAssetStatus_OP>>>("GetAuditAsset",GlobalSetting.Instance.Token);

                if (response?.StatusCode != 200 || response.Data?.Data == null)
                {
                    return;
                }

                var auditMap =
                    response.Data.Data.Where( x => !string.IsNullOrWhiteSpace(x.AssetNumber)).GroupBy(x => x.AssetNumber)
                        .ToDictionary( x => x.Key, x => x.Last().PUDVerificationStatus, StringComparer.OrdinalIgnoreCase); 

                foreach (var asset in AssetsCodes)
                {
                    if (!auditMap.TryGetValue(asset.Asset,out var pudStatus))
                    {
                        // Pending / never audited
                        asset.Statuscolor = Colors.Red;
                        asset.IsEnable = true;
                        continue;
                    }

                    if (pudStatus == 2)
                    {
                        // Rejected - allow re-audit
                        asset.Statuscolor = Colors.Red;
                        asset.IsEnable = true;
                    }
                    else
                    {
                        // Approved
                        asset.Statuscolor = Colors.Green;
                        asset.IsEnable = false;
                        asset.IsSelected = false;
                    }
                }

                UpdateSelectionCount();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[AssetList] Audit status error: {ex}");

                await _dialogs.AlertAsync(ex.Message,"Error","OK");
            }
        }

        #endregion

        #region Navigation

        private async Task OnAssetTappedAsync(AssetCode? asset)
        {
            if (asset == null)
                return;

            try
            {
                await _navigationService.NavigateAsync(nameof(AssetDetailsPage), new NavigationParameters
                {
                    { "AssetCode", asset }, { "supplierId", SupplierId }
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[AssetList] Asset navigation error: {ex}");
            }
        }

        #endregion
    }
}
