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
    public class ProductListPageViewModel : ViewModelBase
    {
        #region Constants
        private const int ROLE_FINANCE = 1;
        #endregion

        #region Fields
        private readonly IUserDialogs _dialogs;
        private readonly ApiCallerService _apiCaller;
        private string _searchText = string.Empty;
        private bool _isAllSelected;
        private int _totalCount;
        private string _countSelectProductCode = "Select All (0)";
        private bool _isBusy;
        #endregion

        #region Properties
        public ObservableCollection<ProductCode> ProductCodes { get; } = new();
        public ObservableCollection<ProductCode> FilteredProductCodes { get; } = new();
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                    ApplyFilter();
            }
        }

        public bool IsAllSelected
        {
            get => _isAllSelected;
            set
            {
                if (SetProperty(ref _isAllSelected, value))
                    SelectAll(value);
            }
        }

        public int TotalCount
        {
            get => _totalCount;
            private set => SetProperty(ref _totalCount, value);
        }

        public string CountSelectProductCode
        {
            get => _countSelectProductCode;
            private set => SetProperty(ref _countSelectProductCode, value);
        }

        public bool IsBusy
        {
            get => _isBusy;
            private set
            {
                if (SetProperty(ref _isBusy, value))
                {
                    BulkVerifyCommand.RaiseCanExecuteChanged();
                }
            }
        }

        public int SupplierId { get; private set; }

        #endregion

        #region Commands

        public DelegateCommand<ProductCode> ItemTapCommand { get; }

        public DelegateCommand BackCommand { get; }

        public DelegateCommand BulkVerifyCommand { get; }

        #endregion

        #region Constructor
        public ProductListPageViewModel(INavigationService navigationService,ApiCallerService apiCaller,IUserDialogs dialogs) : base(navigationService)
        {
            _apiCaller = apiCaller ?? throw new ArgumentNullException(nameof(apiCaller));
            _dialogs = dialogs ?? throw new ArgumentNullException(nameof(dialogs));
            ItemTapCommand = new DelegateCommand<ProductCode>(async item => await OnItemTappedAsync(item));
            BackCommand = new DelegateCommand( async () => await _navigationService.GoBackAsync());
            BulkVerifyCommand = new DelegateCommand(async () => await BulkVerifyAsync(),() => !IsBusy);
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
                {
                    return;
                }
                var user = GlobalSetting.Instance.User;
                if (user == null)
                    return;
                var supplierId = user.RoleId == ROLE_FINANCE && parameters.ContainsKey("SupplierData")? parameters.GetValue<SupplierDto_OP>("SupplierData").SupplierId : user.SupplierId;
                SupplierId = supplierId;
                await LoadDataAsync(supplierId);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ProductList] Navigation error: {ex}");
            }
        }
        #endregion

        #region Load Data

        private async Task LoadDataAsync(int supplierId)
        {
            if (IsBusy)
                return;
            try
            {
                IsBusy = true;
                RaisePropertyChanged(nameof(IsBusy));
                _dialogs.ShowLoading("Loading products...");
                var user = GlobalSetting.Instance.User;
                if (user == null)
                    return;
                var token = GlobalSetting.Instance.Token;
                ProductAssetResponse? response;
                if (user.RoleId == ROLE_FINANCE)
                {
                    var result = await _apiCaller.GetAsync<ProductAssetResponse>($"assetsfin/{supplierId}",token);
                    response = result?.Data;
                }
                else
                {
                    var result = await _apiCaller.GetAsync<ProductAssetResponse>("assets",token);
                    response = result?.Data;
                }

                if (response?.ProductCodes == null)
                {
                    ClearProducts();
                    return;
                }
                var productCodes = response.ProductCodes;
                TotalCount = productCodes.Count;
                RaisePropertyChanged(nameof(TotalCount));
                var tasks = productCodes.Select(product => CreateProductCodeAsync(product,supplierId,token));
                var products = await Task.WhenAll(tasks);
                ProductCodes.Clear();
                foreach (var product in products)
                {
                    if (product != null)
                        ProductCodes.Add(product);
                }

                ApplyFilter();
                await RefreshAuditStatusAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ProductList] Load error: {ex}");
                await _dialogs.AlertAsync("Unable to load products.\n\n" + ex.Message,"Error","OK");
            }
            finally
            {
                _dialogs.HideLoading();
                IsBusy = false;
                RaisePropertyChanged(nameof(IsBusy));
            }
        }

        private async Task<ProductCode?> CreateProductCodeAsync(string productCode,int supplierId,string token)
        {
            try
            {
                var productNumber = productCode.Contains("(")? productCode[..productCode.IndexOf("(")].Trim() : productCode.Trim();
                var response = await _apiCaller.GetAsync<ApiResponse>($"CheckPCAssetNumber/{supplierId}/{productNumber}",token: token);
                var assets = JsonConvert.DeserializeObject<List<string>>( response?.Data?.Data?.ToString() ?? "[]") ?? new List<string>();
                return new ProductCode
                {
                    Product = productCode,
                    Assetlist = assets,
                    Statuscolor = Colors.Red,
                    IsEnable = true,
                    IsSelected = false
                };
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ProductList] Product error: {productCode} - {ex}");

                return new ProductCode
                {
                    Product = productCode,
                    Assetlist = new List<string>(),
                    Statuscolor = Colors.Red,
                    IsEnable = false,
                    IsSelected = false
                };
            }
        }

        private void ClearProducts()
        {
            ProductCodes.Clear();
            FilteredProductCodes.Clear();

            TotalCount = 0;
            IsAllSelected = false;
            UpdateSelectionCount();
        }

        #endregion

        #region Search

        private void ApplyFilter()
        {
            var search = SearchText?.Trim();

            IEnumerable<ProductCode> filtered;

            if (string.IsNullOrWhiteSpace(search))
            {
                filtered = ProductCodes;
            }
            else
            {
                filtered = ProductCodes.Where(x => x.Product?.Contains(search,StringComparison.OrdinalIgnoreCase) == true);
            }

            FilteredProductCodes.Clear();

            foreach (var item in filtered)
            {
                FilteredProductCodes.Add(item);
            }

            UpdateSelectionCount();
        }

        #endregion

        #region Selection

        private void SelectAll(bool select)
        {
            foreach (var product in FilteredProductCodes)
            {
                if (product.Statuscolor == Colors.Red && product.IsEnable)
                {
                    product.IsSelected = select;
                }
            }

            UpdateSelectionCount();
        }

        private void UpdateSelectionCount()
        {
            var count = FilteredProductCodes.Count(x => x.IsSelected);
            CountSelectProductCode = $"Select All ({count})";
            RaisePropertyChanged(nameof(CountSelectProductCode));
        }

        #endregion

        #region Bulk Verification
        private async Task BulkVerifyAsync()
        {
            if (IsBusy)
                return;
            try
            {
                var selectedProducts = FilteredProductCodes.Where(x => x.IsSelected && x.Statuscolor == Colors.Red && x.IsEnable).ToList();
                var assets = selectedProducts.SelectMany(x => x.Assetlist ?? Enumerable.Empty<string>()).Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToList();
                if (assets.Count == 0)
                {
                    await _dialogs.AlertAsync("Please select at least one pending product.","Information","OK");
                    return;
                }

                IsBusy = true;
                RaisePropertyChanged(nameof(IsBusy));
                _dialogs.ShowLoading($"Verifying {assets.Count} asset(s)...");
                var audits = new List<AssetAuditDetail_IP>();
                var token = GlobalSetting.Instance.Token;
                var user = GlobalSetting.Instance.User;
                if (user == null)
                    return;

                foreach (var asset in assets)
                {
                    var assetName = asset;
                    if (assetName.Contains("/"))
                    {
                        assetName = Uri.EscapeDataString(assetName);
                    }
                    var response = await _apiCaller.GetAsync<ApiResponse<AssetDetails_OP>>($"GetAssetDetails/{assetName}",token: token);
                    var details = response?.Data?.Data;
                    if (details == null)
                        continue;

                    audits.Add(new AssetAuditDetail_IP
                    {
                        AssetId = details.AssetID,
                        Asset_Exist = "Yes",
                        Asset_in_Use = "Yes",
                        Asset_plate_Avaiable = "Yes",
                        Asset_plate_Attached = "Yes",
                        SupplierRemark = "Bulk verified",
                        CapturedImage = "-",
                        AuditedBy = user.UserId,
                        ProgressStatus = "Completed",
                        SubSupplierCode = "-",
                        SubSuppilerName = "-"
                    });
                }

                if (audits.Count == 0)
                {
                    await _dialogs.AlertAsync("No valid assets were found.","Information","OK");
                    return;
                }

                var result = await _apiCaller.PostAsync<List<AssetAuditDetail_IP>,ApiResponse>("PostBulkAssetAuditData",audits,token: token);

                if (result?.StatusCode == 200)
                {
                    await _dialogs.AlertAsync("Bulk audit submitted successfully.", "Success", "OK");
                    IsAllSelected = false;
                    RaisePropertyChanged(nameof(IsAllSelected));
                    await RefreshAuditStatusAsync();
                }
                else
                {
                    await _dialogs.AlertAsync(result?.Message ?? "Unable to submit bulk audit.","Error","OK");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ProductList] Bulk verify error: {ex}");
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
                var response = await _apiCaller.GetAsync<ApiResponse<List<AuditedAssetStatus_OP>>>("GetAuditAsset",token: GlobalSetting.Instance.Token);
                if (response?.StatusCode != 200 || response.Data?.Data == null)
                    return;

                var auditedAssets = new HashSet<string>(response.Data.Data.Where(x => !string.IsNullOrWhiteSpace(x.AssetNumber)).Select(x => x.AssetNumber),StringComparer.OrdinalIgnoreCase);
                foreach (var product in ProductCodes)
                {
                    var allAudited = product.Assetlist != null && product.Assetlist.Count > 0 && product.Assetlist.All(asset => auditedAssets.Contains(asset));
                    product.Statuscolor = allAudited ? Colors.Green : Colors.Red;
                    product.IsEnable = !allAudited;
                    if (allAudited)
                        product.IsSelected = false;
                }
                UpdateSelectionCount();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[ProductList] Status error: {ex}");
            }
        }
        #endregion

        #region Item Navigation
        private async Task OnItemTappedAsync(ProductCode? item)
        {
            if (item == null)
                return;

            try
            {
                var supplierId = SupplierId > 0 ? SupplierId : GlobalSetting.Instance.User?.SupplierId ?? 0;

                await _navigationService.NavigateAsync(nameof(AssetListPage), new NavigationParameters
                {
                    { "AuditModel", item },
                    { "supplierId", supplierId }
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"[ProductList] Navigation error: {ex}");
            }
        }

        #endregion
    }
}
