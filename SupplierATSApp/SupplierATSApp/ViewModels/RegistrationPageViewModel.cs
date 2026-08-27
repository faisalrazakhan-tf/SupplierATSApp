//using Acr.UserDialogs;
//using CPMCD.Dotvanta.ApiCaller;
//using SupplierATSApp.Models;

//using SupplierATSApp.Services;
//using SupplierATSApp.Services.Interface;
//using SupplierATSApp.ViewModels.Base;
//using System;
//using System.Collections.Generic;
//using System.Collections.ObjectModel;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace SupplierATSApp.ViewModels
//{
//    public class RegistrationPageViewModel : ViewModelBase
//    {
//        private readonly IApiService _apiservice;
//        private readonly IUserDialogs _userDialog;
//        private readonly ApiCallerService _apiCaller;

//        private ObservableCollection<ProductCode_OP> _productCodes;
//        public ObservableCollection<ProductCode_OP> ProductCodes
//        {
//            get => _productCodes;
//            set => SetProperty(ref _productCodes, value);
//        }


//        private ProductCode_OP _selectedProductCode;
//        public ProductCode_OP SelectedProductCode
//        {
//            get => _selectedProductCode;
//            set => SetProperty(ref _selectedProductCode, value);
//        }

//        #region Property
//        private string _assetNumber;
//        public string assetNumber
//        {
//            get => _assetNumber;
//            set => SetProperty(ref _assetNumber, value);
//        }
//        private string _Description;
//        public string Description
//        {
//            get => _Description;
//            set => SetProperty(ref _Description, value);
//        }
//        private string _partNumber;
//        public string partNumber
//        {
//            get => _partNumber;
//            set => SetProperty(ref _partNumber, value);
//        }
//        private string _ServicePartNumber;
//        public string ServicePartNumber
//        {
//            get => _ServicePartNumber;
//            set => SetProperty(ref _ServicePartNumber, value);
//        }
//        private string _Model;
//        public string Model
//        {
//            get => _Model;
//            set => SetProperty(ref _Model, value);
//        }
//        private string _TargetDate;
//        public string TargetDate
//        {
//            get => _TargetDate;
//            set => SetProperty(ref _TargetDate, value);
//        }
//        private string _AuditRemark;
//        public string AuditRemark
//        {
//            get => _AuditRemark;
//            set => SetProperty(ref _AuditRemark, value);
//        }

//        #endregion
//        public DelegateCommand BackButtonCommand { get; set; }
//        public DelegateCommand SubmitCommand { get; set; }
//        public RegistrationPageViewModel(INavigationService navigationService, IUserDialogs userDialogs, ApiCallerService apiCaller) : base(navigationService)
//        {
//            _userDialog = userDialogs;
//            _apiservice = new ApiServices();
//            _apiCaller = apiCaller;
//            BackButtonCommand = new DelegateCommand(BackButtonCommandHandler);
//            SubmitCommand = new DelegateCommand(SubmitCommandHandler);

//            LoadProductList();
//        }

//        private async void LoadProductList()
//        {
//            try
//            {
//                var list = await _apiCaller.GetAsync<ApiResponse<List<ProductCode_OP>>>("GetProductCodeList", GlobalSetting.Instance.Token);
//                if (list.StatusCode == 200)
//                {
//                    ProductCodes = new ObservableCollection<ProductCode_OP>(list.Data.Data);
//                    RaisePropertyChanged(nameof(ProductCodes));
//                }
//            }
//            catch (Exception ex)
//            {
//                _userDialog.Alert(ex.Message);
//            }
//        }
//        private async void SubmitCommandHandler()
//        {
//            _userDialog.ShowLoading("Loading...");

//            try
//            {
//                if (IsInvalidInput())
//                {
//                    await _userDialog.AlertAsync("All fields are mandatory", "Info", "Ok");
//                    return;
//                }

//                var request = BuildRequest();

//                var response = GlobalSetting.Instance.User.RoleId == 1
//                   ? await _apiCaller.PostAsync<SupplierAssetModel_IP, ApiResponse>("RegisterAssetByFinace", request ,GlobalSetting.Instance.Token)
//                   : await _apiCaller.PostAsync<SupplierAssetModel_IP, ApiResponse>("PostAssetRegistration", request ,GlobalSetting.Instance.Token);
//                if (response == null)
//                {
//                    await _userDialog.AlertAsync("No response from server", "Error", "Ok");
//                    return;
//                }

//                await _userDialog.AlertAsync(response.Data.Message,response.Data.StatusCode == 200 ? "Info" : "Error","Ok");

//                if (response.StatusCode == 200)
//                    await _navigationService.GoBackAsync();
//            }
//            catch (Exception ex)
//            {
//                await _userDialog.AlertAsync(ex.Message, "Error", "Ok");
//            }
//            finally
//            {
//                _userDialog.HideLoading();
//            }
//        }

//        private bool IsInvalidInput() =>
//            string.IsNullOrWhiteSpace(assetNumber) ||
//            string.IsNullOrWhiteSpace(Description) ||
//            string.IsNullOrWhiteSpace(partNumber) ||
//            string.IsNullOrWhiteSpace(Model) ||
//            string.IsNullOrWhiteSpace(TargetDate) ||
//            SelectedProductCode == null;

//        private SupplierAssetModel_IP BuildRequest() => new()
//        {
//            ProductId = SelectedProductCode.ID,
//            AssetNumber = assetNumber.Trim(),
//            Description = Description.Trim(),
//            PartNumber = partNumber.Trim(),
//            ServicePartNumber = NormalizeServicePart(ServicePartNumber),
//            Model = Model.Trim(),
//            PutToUseDate = DateTime.Parse(TargetDate),
//            Remark = string.IsNullOrWhiteSpace(AuditRemark) ? "-" : AuditRemark.Trim(),
//            CreatedBy = GlobalSetting.Instance.User.UserId
//        };

//        private static string NormalizeServicePart(string input) =>
//            string.IsNullOrWhiteSpace(input) ? "-" : string.Join(",",input.Split(',').Select(x => x.Trim()).Where(x => x.Length > 0));
//        private async void BackButtonCommandHandler()
//        {
//            await _navigationService.GoBackAsync();
//        }
//    }
//}


using Acr.UserDialogs;
using CPMCD.Dotvanta.ApiCaller;
using SupplierATSApp.Models;
using SupplierATSApp.Services;
using SupplierATSApp.Services.Interface;
using SupplierATSApp.ViewModels.Base;
using System.Collections.ObjectModel;

namespace SupplierATSApp.ViewModels
{
    public class RegistrationPageViewModel : ViewModelBase
    {
        #region Fields

        private readonly IApiService _apiService;
        private readonly IUserDialogs _userDialog;
        private readonly ApiCallerService _apiCaller;

        private ObservableCollection<ProductCode_OP> _productCodes = new();

        private ProductCode_OP? _selectedProductCode;

        private string _assetNumber = string.Empty;
        private string _description = string.Empty;
        private string _partNumber = string.Empty;
        private string _servicePartNumber = string.Empty;
        private string _model = string.Empty;
        private string _targetDate = string.Empty;
        private string _auditRemark = string.Empty;

        private bool _isBusy;

        #endregion

        #region Collections
        public ObservableCollection<ProductCode_OP> ProductCodes
        {
            get => _productCodes;
            set => SetProperty(ref _productCodes, value);
        }
        #endregion

        #region Properties
        public ProductCode_OP? SelectedProductCode
        {
            get => _selectedProductCode;
            set => SetProperty(ref _selectedProductCode,value);
        }
        public string assetNumber
        {
            get => _assetNumber;
            set => SetProperty(ref _assetNumber,value);
        }
        public string Description
        {
            get => _description;
            set => SetProperty(ref _description,value);
        }
        public string partNumber
        {
            get => _partNumber;
            set => SetProperty(ref _partNumber,value);
        }
        public string ServicePartNumber
        {
            get => _servicePartNumber;
            set => SetProperty(ref _servicePartNumber,value);
        }
        public string Model
        {
            get => _model;
            set => SetProperty(ref _model,value);
        }
        public string TargetDate
        {
            get => _targetDate;
            set => SetProperty(ref _targetDate,value);
        }
        public string AuditRemark
        {
            get => _auditRemark;
            set => SetProperty(ref _auditRemark,value);
        }
        public bool IsBusy
        {
            get => _isBusy;
            set
            {
                if (SetProperty(ref _isBusy, value))
                {
                    RaisePropertyChanged(nameof(IsNotBusy));
                    RaisePropertyChanged(nameof(CanSubmit));
                }
            }
        }
        public bool IsNotBusy => !IsBusy;
        public bool CanSubmit => !IsBusy;
        #endregion

        #region Commands
        public DelegateCommand BackButtonCommand { get; }
        public DelegateCommand SubmitCommand { get; }
        #endregion

        #region Constructor
        public RegistrationPageViewModel(INavigationService navigationService,IUserDialogs userDialogs,ApiCallerService apiCaller) : base(navigationService)
        {
            _userDialog = userDialogs ?? throw new ArgumentNullException(nameof(userDialogs));
            _apiCaller = apiCaller ?? throw new ArgumentNullException(nameof(apiCaller));
            _apiService = new ApiServices();
            BackButtonCommand = new DelegateCommand(async () => await GoBackAsync());
            SubmitCommand = new DelegateCommand(async () => await SubmitAsync());
            _ = LoadProductListAsync();
        }
        #endregion

        #region Load Products
        private async Task LoadProductListAsync()
        {
            if (IsBusy)
                return;
            try
            {
                IsBusy = true;
                RaisePropertyChanged(nameof(IsBusy));
                var response = await _apiCaller.GetAsync<ApiResponse<List<ProductCode_OP>>>("GetProductCodeList",GlobalSetting.Instance.Token);
                if (response == null)
                {
                    await ShowErrorAsync("No response from server.");
                    return;
                }
                if (response.StatusCode != 200)
                {
                    await ShowErrorAsync(response.Message ?? "Unable to load product codes.");
                    return;
                }
                var products = response.Data?.Data;
                if (products == null)
                {
                    ProductCodes = new ObservableCollection<ProductCode_OP>();
                    return;
                }
                ProductCodes = new ObservableCollection<ProductCode_OP>(products);
                RaisePropertyChanged(nameof(ProductCodes));
            }
            catch (Exception ex)
            {
                await ShowErrorAsync(ex.Message);
            }
            finally
            {
                IsBusy = false;
                RaisePropertyChanged(nameof(IsBusy));
            }
        }
        #endregion

        #region Submit
        private async Task SubmitAsync()
        {
            if (IsBusy)
                return;

            if (IsInvalidInput())
            {
                await _userDialog.AlertAsync("Please complete all mandatory fields.","Required Fields","OK");
                return;
            }

            try
            {
                IsBusy = true;
                RaisePropertyChanged(nameof(IsBusy));
                _userDialog.ShowLoading("Registering asset...");
                var request = BuildRequest();
                ApiResponse? response;
                if (GlobalSetting.Instance.User?.RoleId == 1)
                {
                    var result = await _apiCaller.PostAsync<SupplierAssetModel_IP, ApiResponse>("RegisterAssetByFinace", request, GlobalSetting.Instance.Token);
                    response = result.Data;
                }
                else
                {
                    var result = await _apiCaller.PostAsync<SupplierAssetModel_IP, ApiResponse>("PostAssetRegistration", request, GlobalSetting.Instance.Token);
                    response = result.Data;
                }   
                if (response == null)
                {
                    await _userDialog.AlertAsync("No response from server.","Error","OK");
                    return;
                }
                var success = response.StatusCode == 200;
                var message = response.Message ?? (success ? "Asset registered successfully." : "Unable to register asset.");
                await _userDialog.AlertAsync(message, success ? "Success" : "Error", "OK");
                if (success)
                {
                    await _navigationService.GoBackAsync();
                }
            }
            catch (FormatException)
            {
                await _userDialog.AlertAsync("Please enter a valid Put To Use Date.","Invalid Date","OK");
            }
            catch (Exception ex)
            {
                await ShowErrorAsync(ex.Message);
            }
            finally
            {
                _userDialog.HideLoading();
                IsBusy = false;
                RaisePropertyChanged(nameof(IsBusy));
            }
        }
        #endregion

        #region Validation
        private bool IsInvalidInput()
        {
            if (SelectedProductCode == null)
                return true;
            if (string.IsNullOrWhiteSpace(assetNumber))
                return true;
            if (string.IsNullOrWhiteSpace(Description))
                return true;
            if (string.IsNullOrWhiteSpace(partNumber))
                return true;
            if (string.IsNullOrWhiteSpace(Model))
                return true;
            if (string.IsNullOrWhiteSpace(TargetDate))
                return true;
            return false;
        }
        #endregion

        #region Build Request
        private SupplierAssetModel_IP BuildRequest()
        {
            if (SelectedProductCode == null)
                throw new InvalidOperationException("Product code is required.");

            if (!DateTime.TryParse(TargetDate,out var putToUseDate))
            {
                throw new FormatException();
            }

            return new SupplierAssetModel_IP
            {
                ProductId = SelectedProductCode.ID,
                AssetNumber = assetNumber.Trim(),
                Description = Description.Trim(),
                PartNumber = partNumber.Trim(),
                ServicePartNumber = NormalizeServicePart(ServicePartNumber),
                Model = Model.Trim(),
                PutToUseDate = putToUseDate,
                Remark = string.IsNullOrWhiteSpace(AuditRemark) ? "-" : AuditRemark.Trim(),
                CreatedBy = GlobalSetting.Instance.User?.UserId ?? 0
            };
        }
        #endregion

        #region Service Part Number
        private static string NormalizeServicePart(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return "-";

            var values = input.Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(x => x.Trim()).Where(x => x.Length > 0)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();
            return values.Count == 0 ? "-" : string.Join(",", values);
        }
        #endregion

        #region Navigation
        private async Task GoBackAsync()
        {
            if (IsBusy)
                return;
            await _navigationService.GoBackAsync();
        }
        #endregion

        #region Error

        private async Task ShowErrorAsync(string message)
        {
            await _userDialog.AlertAsync(message,"Error","OK");
        }
        #endregion
    }
}
