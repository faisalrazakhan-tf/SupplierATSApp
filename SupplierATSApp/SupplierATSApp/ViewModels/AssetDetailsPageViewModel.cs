using Acr.UserDialogs;
using CPMCD.Dotvanta.ApiCaller;
using SupplierATSApp.Models;

using SupplierATSApp.Services;
using SupplierATSApp.Services.Interface;
using SupplierATSApp.ViewModels.Base;
using SupplierATSApp.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplierATSApp.ViewModels
{
    public class AssetDetailsPageViewModel : ViewModelBase
    {
        private readonly IUserDialogs _userDialog;
        private readonly IApiService _apiService;
        private readonly ApiCallerService _apiCaller;
        public DelegateCommand<AssetAuditDetails_OP> ListTappedCommand { get; set; }
        public DelegateCommand BackButtonCommand { get; set; }
        public DelegateCommand SubmitCommand { get; set; }
        public List<Location_OP> LocationModels { get; set; }
        public string Totalcount { get; set; }
        public LocationModel SelectedLocation { get; set; }

        #region Bindable Data
        private string _assetTagNumber;
        public string AssetTagNumber
        {
            get => _assetTagNumber;
            set => SetProperty(ref _assetTagNumber, value);
        }
        private string _productCode;
        public string productCode
        {
            get => _productCode;
            set => SetProperty(ref _productCode, value);
        }
        private string _PartNumber;
        public string PartNumber
        {
            get => _PartNumber;
            set => SetProperty(ref _PartNumber, value);
        }
        private string _ServicePartNumber;
        public string ServicePartNumber
        {
            get => _ServicePartNumber;
            set => SetProperty(ref _ServicePartNumber, value);
        }
        private string _Description;
        public string Description
        {
            get => _Description;
            set => SetProperty(ref _Description, value);
        }
        public int AssetId { get; set; }

        //Enter Field
        public string SubSupplierName { get; set; }
        public string SubSupplierCode { get; set; }
        public string RackNumber { get; set; }

        public string AssetHeight { get; set; }
        public string AssetWeight { get; set; }
        public string AssetWidth { get; set; }
        public string AssetLength { get; set; }

        /////////////////////////////////////
        private ObservableCollection<string> _itemsExist;
        public ObservableCollection<string> ItemsExist
        {
            get => _itemsExist;
            set => SetProperty(ref _itemsExist, value);
        }

        private string _selectedItemExist;
        public string SelectedItemExist
        {
            get => _selectedItemExist;
            set => SetProperty(ref _selectedItemExist, value);
        }
        ////////////////////////////////////

        /////////////////////////////////////
        private ObservableCollection<string> _itemsUse;
        public ObservableCollection<string> ItemsUse
        {
            get => _itemsUse;
            set => SetProperty(ref _itemsUse, value);
        }

        private string _selectedItemUse;
        public string SelectedItemUse
        {
            get => _selectedItemUse;
            set
            {
                if (SetProperty(ref _selectedItemUse, value))
                {
                    if (_selectedItemUse == "No")
                    {
                        IsReturnToTKM = true;
                        RaisePropertyChanged(nameof(IsReturnToTKM));
                    }
                    else
                    {
                        IsReturnToTKM = false;
                        RaisePropertyChanged(nameof(IsReturnToTKM));
                    }
                }
            }
        }

        private bool _IsReturnToTKM;
        public bool IsReturnToTKM
        {
            get => _IsReturnToTKM;
            set => SetProperty(ref _IsReturnToTKM, value);
        }
        private bool _IsVisibleForRetrunTKM;
        public bool IsVisibleForRetrunTKM
        {
            get => _IsVisibleForRetrunTKM;
            set => SetProperty(ref _IsVisibleForRetrunTKM, value);
        }
        ////////////////////////////////////
        /////////////////////////////////////
        private ObservableCollection<string> _ItemsPlateAval;
        public ObservableCollection<string> ItemsPlateAval
        {
            get => _ItemsPlateAval;
            set => SetProperty(ref _ItemsPlateAval, value);
        }

        private string _selectedItemsPlateAval;
        public string SelectedItemsPlateAval
        {
            get => _selectedItemsPlateAval;
            set => SetProperty(ref _selectedItemsPlateAval, value);
        }
        ////////////////////////////////////
        /////////////////////////////////////
        private ObservableCollection<string> _ItemsPlateAttc;
        public ObservableCollection<string> ItemsPlateAttc
        {
            get => _ItemsPlateAttc;
            set => SetProperty(ref _ItemsPlateAttc, value);
        }

        private string _selectedItemsPlateAttc;
        public string SelectedItemsPlateAttc
        {
            get => _selectedItemsPlateAttc;
            set => SetProperty(ref _selectedItemsPlateAttc, value);
        }
        ////////////////////////////////////
        public string SupplierRemark { get; set; }
        //////////////////////////////////////
        private readonly IImageCompressor _imageCompressor;
        public byte[] StandardImage { get; set; }
        private string imageName { get; set; }
        private ImageSource capturedImage;
        public ImageSource CapturedImage
        {
            get { return capturedImage; }
            set { SetProperty(ref capturedImage, value); }
        }
        public DelegateCommand CaptureImageCommand { get; set; }
        ////////////////////////////////////

        #endregion
        public AssetDetailsPageViewModel(IImageCompressor imageCompressor, INavigationService navigationService, IUserDialogs userDialogs, ApiCallerService apiCaller) : base(navigationService)
        {
            _imageCompressor = imageCompressor;
            _userDialog = userDialogs;
            _apiService = new ApiServices();
            _apiCaller = apiCaller;
            BackButtonCommand = new DelegateCommand(BackButtonCommandHandler);
            CaptureImageCommand = new DelegateCommand(CaptureImageCommandHandler);
            SubmitCommand = new DelegateCommand(SubmitCommandHandler);
        }
        public int sid { get; set; }
        public override void OnNavigatedTo(INavigationParameters parameters)
        {
            base.OnNavigatedTo(parameters);
            if (parameters.GetNavigationMode() == Prism.Navigation.NavigationMode.New || parameters.GetNavigationMode() == Prism.Navigation.NavigationMode.Back)
            {
                if (parameters.ContainsKey("AssetCode") && parameters["AssetCode"] is AssetCode code)
                {
                    if (parameters.ContainsKey("supplierId") && parameters["supplierId"] is int ids)
                    {
                        sid = ids;
                        ApiCalling(code.Asset);
                    }
                }

            }
        }

        private async void ApiCalling(string asset)
        {
            try
            {
                _userDialog.ShowLoading("Loading...");

                if (!string.IsNullOrEmpty(asset) && asset.Contains("/"))
                {
                    asset = Uri.EscapeDataString(asset);
                }
                var result = await _apiCaller.GetAsync<ApiResponse<AssetDetails_OP>>($"GetAssetDetails/{asset}", token: GlobalSetting.Instance.Token);
                if (result.StatusCode == 200)
                {
                    Console.WriteLine(result.Data.Message);
                    var data = new AssetDetails_OP
                    {
                        AssetID = result.Data.Data.AssetID,
                        AssetNumber = result.Data.Data.AssetNumber,
                        Description = result.Data.Data.Description,
                        ServicePartNumbers = result.Data.Data.ServicePartNumbers,
                        PartNumber = result.Data.Data.PartNumber,
                        ProductCode = result.Data.Data.ProductCode,
                        //Statuscolor = result.Status.ToLower() == "active" ? Color.FromArgb("#00A300") : Color.FromArgb("#EE2024")
                    };

                    BindingDataToFeilds(data);
                }
                else if (result.StatusCode == 404)
                {
                    _userDialog.Alert(result.ErrorDetails + "\n" + result.Message, "Alert - 404", "Ok");
                }
                else if (result.StatusCode == 401)
                {
                    _userDialog.Alert(result.ErrorDetails + "\n" + result.Message, "Alert - 401", "Ok");
                }
                else if (result.StatusCode == 500)
                {
                    _userDialog.Alert(result.ErrorDetails + "\n" + result.Message, "Alert - 500", "Ok");
                }
                else if (result.StatusCode == 400)
                {
                    _userDialog.Alert(result.ErrorDetails + "\n" + result.Message, "Alert - 400", "Ok");
                }
                else if (result.StatusCode == 403)
                {
                    _userDialog.Alert(result.ErrorDetails + "\n" + result.Message, "Alert - 403", "Ok");
                }
                else
                {
                    _userDialog.Alert("Something went wrong. Please try again.", "Alert", "Ok");
                }
            }
            catch (Exception ex)
            {
                _userDialog.Alert(ex.Message, "Error", "Ok");
            }
            finally
            {
                _userDialog.HideLoading();
            }
        }

        private void BindingDataToFeilds(AssetDetails_OP data)
        {
            try
            {
                //Binding data to entry Field
                AssetId = data.AssetID;
                AssetTagNumber = data.AssetNumber;
                productCode = data.ProductCode;
                PartNumber = data.PartNumber;
                ServicePartNumber = data.ServicePartNumbers;
                Description = data.Description;
                ItemsExist = new ObservableCollection<string> { "Yes", "No" };
                ItemsUse = new ObservableCollection<string> { "Yes", "No" };
                ItemsPlateAval = new ObservableCollection<string> { "Yes", "No" };
                ItemsPlateAttc = new ObservableCollection<string> { "Yes", "No" };

                LoadHomePageItems();

                //Raise Property
                RaisePropertyChanged(nameof(AssetTagNumber));
                RaisePropertyChanged(nameof(productCode));
                RaisePropertyChanged(nameof(PartNumber));
                RaisePropertyChanged(nameof(ServicePartNumber));
                RaisePropertyChanged(nameof(Description));
                RaisePropertyChanged(nameof(ItemsExist));
                RaisePropertyChanged(nameof(ItemsUse));
                RaisePropertyChanged(nameof(ItemsPlateAval));
                RaisePropertyChanged(nameof(ItemsPlateAttc));

            }
            catch (Exception ex)
            {
                _userDialog.Alert(ex.Message, "Error", "Ok");
            }
        }

        public async void CaptureImageCommandHandler()
        {
            try
            {
                var status = await Permissions.RequestAsync<Permissions.Camera>();
                if (status != PermissionStatus.Granted)
                {
                    await _userDialog.AlertAsync("Camera permission denied.", "Error", "OK");
                    return;
                }

                if (!MediaPicker.IsCaptureSupported)
                {
                    await _userDialog.AlertAsync("Camera not supported on this device.", "Error", "OK");
                    return;
                }

                var photo = await MediaPicker.CapturePhotoAsync();
                if (photo != null)
                {
                    CapturedImage = ImageSource.FromFile(photo.FullPath);
                    RaisePropertyChanged(nameof(CapturedImage));

                    byte[] fileBytes;
                    using (var stream = new FileStream(photo.FullPath, FileMode.Open, FileAccess.Read))
                    {
                        using (var reader = new BinaryReader(stream))
                        {
                            fileBytes = reader.ReadBytes((int)stream.Length);
                        }
                    }

                    // Compress the image
                    int compressionQuality = 30;
                    byte[] compressedFileBytes = _imageCompressor.CompressImage(fileBytes, compressionQuality);

                    if (compressedFileBytes == null || compressedFileBytes.Length == 0)
                    {
                        await _userDialog.AlertAsync("Compressed image is empty.", "Error", "OK");
                        return;
                    }

                    StandardImage = compressedFileBytes;
                    RaisePropertyChanged(nameof(StandardImage));
                }
            }
            catch (Exception ex)
            {
                await _userDialog.AlertAsync($"Error: {ex.Message}", "Error", "OK");
            }
        }



        public async void SubmitCommandHandler()
        {
            try
            {

                // ---- VALIDATION ----
                if (string.IsNullOrWhiteSpace(RackNumber))
                {
                    await _userDialog.AlertAsync("Please enter Rack Number.", "Validation", "OK");
                    return;
                }

                if (string.IsNullOrWhiteSpace(SelectedItemExist))
                {
                    await _userDialog.AlertAsync("Please select Asset Exist.", "Validation", "OK");
                    return;
                }

                if (string.IsNullOrWhiteSpace(SelectedItemUse))
                {
                    await _userDialog.AlertAsync("Please select Asset In Use.", "Validation", "OK");
                    return;
                }

                if (IsReturnToTKM)
                {
                    // Return to TKM case -> Plate dropdowns optional, dimensions mandatory
                    if (string.IsNullOrWhiteSpace(AssetLength) ||
                        string.IsNullOrWhiteSpace(AssetHeight) ||
                        string.IsNullOrWhiteSpace(AssetWidth) ||
                        string.IsNullOrWhiteSpace(AssetWeight))
                    {
                        await _userDialog.AlertAsync("Please enter all dimensions (Length, Height, Width, Weight) for Return to TKM.", "Validation", "OK");
                        return;
                    }
                    // SelectedItemsPlateAval / SelectedItemsPlateAttc -> not validated, optional
                }
                else
                {
                    // Normal case -> Plate dropdowns mandatory
                    if (string.IsNullOrWhiteSpace(SelectedItemsPlateAval))
                    {
                        await _userDialog.AlertAsync("Please select Plate Available.", "Validation", "OK");
                        return;
                    }
                    if (string.IsNullOrWhiteSpace(SelectedItemsPlateAttc))
                    {
                        await _userDialog.AlertAsync("Please select Plate Attached.", "Validation", "OK");
                        return;
                    }
                }
                // ---- END VALIDATION ----


                _userDialog.ShowLoading("Loading...");
                if (StandardImage != null)
                {
                    imageName = AssetTagNumber + DateTime.Now.ToString("ddMMyyyy_HHmmss") + ".jpg";
                    RaisePropertyChanged(nameof(imageName));
                }

                AssetAuditDetail_IP input = new AssetAuditDetail_IP();
                input.AssetId = AssetId;
                input.SupplierId = GlobalSetting.Instance.User.SupplierId;
                input.RackNumber = RackNumber;
                input.SubSupplierCode = SubSupplierCode ?? "-";
                input.SubSuppilerName = SubSupplierName ?? "-";
                input.Asset_Exist = SelectedItemExist ?? "-";
                input.Asset_in_Use = SelectedItemUse ?? "-";
                input.Asset_plate_Attached = SelectedItemsPlateAttc ?? "-";
                input.Asset_plate_Avaiable = SelectedItemsPlateAval ?? "-";
                input.SupplierRemark = SupplierRemark ?? "-";
                if (imageName == null)
                    input.CapturedImage = "-";
                else
                    input.CapturedImage = imageName;
                input.AuditedBy = GlobalSetting.Instance.User.UserId;
                input.ProgressStatus = "Verified by the Supplier";

                if (StandardImage != null)
                {
                    var picUpdation = await _apiService.UploadImageAsync(StandardImage, imageName, "Masters");
                    if (picUpdation)
                    {
                        var postResult = await _apiCaller.PostAsync<AssetAuditDetail_IP, ApiResponse>("PostAssetAuditData", input, token: GlobalSetting.Instance.Token);
                        if (postResult.StatusCode == 200)
                        {
                            _userDialog.Alert(postResult.Message, "Sucess", "OK");
                            await _navigationService.GoBackAsync();
                        }
                        else
                        {
                            _userDialog.Alert(postResult.Message + "\n" + postResult.ErrorDetails, "Alert", "Ok");
                            return;
                        }
                    }
                    else
                    {
                        _userDialog.Alert("Not submitted", "Alert", "Ok");
                        return;
                    }
                }
                else
                {
                    var result = await _apiCaller.PostAsync<AssetAuditDetail_IP, ApiResponse>("PostAssetAuditData", input, token: GlobalSetting.Instance.Token);
                    if (result.StatusCode == 200)
                    {
                        _userDialog.Alert(result.Data.Message, "Sucess", "OK");
                        await _navigationService.GoBackAsync();
                    }
                    else
                    {
                        _userDialog.Alert(result.Message + "\n" + result.ErrorDetails + "\n" + result.Data.Message, "Alert", "Ok");
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                await _userDialog.AlertAsync(ex.Message + "" + ex.StackTrace, "Submit Error", "Ok");
            }
            finally
            {
                _userDialog.HideLoading();
            }
        }

        private async void BackButtonCommandHandler()
        {
            await _navigationService.GoBackAsync();
        }

        private async void LoadHomePageItems()
        {
            try
            {
                LocationModels = new List<Location_OP>();
                var result = await _apiCaller.GetAsync<ApiResponse<List<Location_OP>>>($"GetLocationList/{sid}", token: GlobalSetting.Instance.Token);
                if (result.StatusCode == 200)
                {
                    if (result.Data.Data != null)
                    {
                        var loc = result.Data.Data.ToList();
                        LocationModels = loc;
                        RaisePropertyChanged(nameof(LocationModels));
                    }
                    else
                    {
                        _userDialog.Alert("No location found for this supplier.", "Alert", "Ok");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message + " " + ex.StackTrace);
            }
        }
    }
}

//using Acr.UserDialogs;
//using CPMCD.Dotvanta.ApiCaller;
//using SupplierATSApp.Models;
//using SupplierATSApp.Services;
//using SupplierATSApp.Services.Interface;
//using SupplierATSApp.ViewModels.Base;
//using SupplierATSApp.Views;
//using System.Collections.ObjectModel;

//namespace SupplierATSApp.ViewModels
//{
//    public class AssetDetailsPageViewModel : ViewModelBase
//    {
//        #region Fields

//        private readonly IUserDialogs _userDialog;
//        private readonly IApiService _apiService;
//        private readonly ApiCallerService _apiCaller;
//        private readonly IImageCompressor _imageCompressor;

//        private string _assetTagNumber = string.Empty;
//        private string _productCode = string.Empty;
//        private string _partNumber = string.Empty;
//        private string _servicePartNumber = string.Empty;
//        private string _description = string.Empty;

//        private string _subSupplierName = string.Empty;
//        private string _subSupplierCode = string.Empty;
//        private string _rackNumber = string.Empty;

//        private string _assetHeight = string.Empty;
//        private string _assetWeight = string.Empty;
//        private string _assetWidth = string.Empty;
//        private string _assetLength = string.Empty;

//        private string _selectedItemExist = string.Empty;
//        private string _selectedItemUse = string.Empty;

//        private string _selectedItemsPlateAval = string.Empty;
//        private string _selectedItemsPlateAttc = string.Empty;

//        private string _supplierRemark = string.Empty;

//        private bool _isReturnToTKM;
//        private bool _isBusy;

//        private ImageSource? _capturedImage;

//        private byte[]? _standardImage;

//        private string? _imageName;

//        private LocationModel? _selectedLocation;

//        #endregion


//        #region Collections

//        public ObservableCollection<string> ItemsExist { get; }
//            = new()
//            {
//                "Yes",
//                "No"
//            };

//        public ObservableCollection<string> ItemsUse { get; }
//            = new()
//            {
//                "Yes",
//                "No"
//            };

//        public ObservableCollection<string> ItemsPlateAval { get; }
//            = new()
//            {
//                "Yes",
//                "No"
//            };

//        public ObservableCollection<string> ItemsPlateAttc { get; }
//            = new()
//            {
//                "Yes",
//                "No"
//            };

//        public ObservableCollection<Location_OP> LocationModels { get; }
//            = new();

//        #endregion


//        #region Properties

//        public int AssetId { get; private set; }

//        public int SupplierId { get; private set; }


//        public string AssetTagNumber
//        {
//            get => _assetTagNumber;
//            set => SetProperty(
//                ref _assetTagNumber,
//                value);
//        }


//        public string productCode
//        {
//            get => _productCode;
//            set => SetProperty(
//                ref _productCode,
//                value);
//        }


//        public string PartNumber
//        {
//            get => _partNumber;
//            set => SetProperty(
//                ref _partNumber,
//                value);
//        }


//        public string ServicePartNumber
//        {
//            get => _servicePartNumber;
//            set => SetProperty(
//                ref _servicePartNumber,
//                value);
//        }


//        public string Description
//        {
//            get => _description;
//            set => SetProperty(
//                ref _description,
//                value);
//        }


//        public string SubSupplierName
//        {
//            get => _subSupplierName;
//            set => SetProperty(
//                ref _subSupplierName,
//                value);
//        }


//        public string SubSupplierCode
//        {
//            get => _subSupplierCode;
//            set => SetProperty(
//                ref _subSupplierCode,
//                value);
//        }


//        public string RackNumber
//        {
//            get => _rackNumber;
//            set => SetProperty(
//                ref _rackNumber,
//                value);
//        }


//        public string AssetHeight
//        {
//            get => _assetHeight;
//            set => SetProperty(
//                ref _assetHeight,
//                value);
//        }


//        public string AssetWeight
//        {
//            get => _assetWeight;
//            set => SetProperty(
//                ref _assetWeight,
//                value);
//        }


//        public string AssetWidth
//        {
//            get => _assetWidth;
//            set => SetProperty(
//                ref _assetWidth,
//                value);
//        }


//        public string AssetLength
//        {
//            get => _assetLength;
//            set => SetProperty(
//                ref _assetLength,
//                value);
//        }


//        public string SelectedItemExist
//        {
//            get => _selectedItemExist;
//            set => SetProperty(
//                ref _selectedItemExist,
//                value);
//        }


//        public string SelectedItemUse
//        {
//            get => _selectedItemUse;

//            set
//            {
//                if (!SetProperty(
//                        ref _selectedItemUse,
//                        value))
//                {
//                    return;
//                }

//                IsReturnToTKM =
//                    string.Equals(
//                        value,
//                        "No",
//                        StringComparison.OrdinalIgnoreCase);
//            }
//        }


//        public bool IsReturnToTKM
//        {
//            get => _isReturnToTKM;

//            set => SetProperty(
//                ref _isReturnToTKM,
//                value);
//        }


//        public string SelectedItemsPlateAval
//        {
//            get => _selectedItemsPlateAval;

//            set => SetProperty(
//                ref _selectedItemsPlateAval,
//                value);
//        }


//        public string SelectedItemsPlateAttc
//        {
//            get => _selectedItemsPlateAttc;

//            set => SetProperty(
//                ref _selectedItemsPlateAttc,
//                value);
//        }


//        public string SupplierRemark
//        {
//            get => _supplierRemark;

//            set => SetProperty(
//                ref _supplierRemark,
//                value);
//        }


//        public LocationModel? SelectedLocation
//        {
//            get => _selectedLocation;

//            set => SetProperty(
//                ref _selectedLocation,
//                value);
//        }


//        public ImageSource? CapturedImage
//        {
//            get => _capturedImage;

//            set => SetProperty(
//                ref _capturedImage,
//                value);
//        }


//        public byte[]? StandardImage
//        {
//            get => _standardImage;

//            private set => SetProperty(
//                ref _standardImage,
//                value);
//        }


//        public bool IsBusy
//        {
//            get => _isBusy;

//            private set => SetProperty(
//                ref _isBusy,
//                value);
//        }

//        #endregion


//        #region Commands

//        public DelegateCommand BackButtonCommand { get; }

//        public DelegateCommand CaptureImageCommand { get; }

//        public DelegateCommand SubmitCommand { get; }

//        #endregion


//        #region Constructor

//        public AssetDetailsPageViewModel(
//            IImageCompressor imageCompressor,
//            INavigationService navigationService,
//            IUserDialogs userDialogs,
//            ApiCallerService apiCaller)
//            : base(navigationService)
//        {
//            _imageCompressor =
//                imageCompressor ??
//                throw new ArgumentNullException(
//                    nameof(imageCompressor));

//            _userDialog =
//                userDialogs ??
//                throw new ArgumentNullException(
//                    nameof(userDialogs));

//            _apiCaller =
//                apiCaller ??
//                throw new ArgumentNullException(
//                    nameof(apiCaller));

//            _apiService =
//                new ApiServices();


//            BackButtonCommand =
//                new DelegateCommand(
//                    async () =>
//                        await GoBackAsync());


//            CaptureImageCommand =
//                new DelegateCommand(
//                    async () =>
//                        await CaptureImageAsync());


//            SubmitCommand =
//                new DelegateCommand(
//                    async () =>
//                        await SubmitAsync());
//        }

//        #endregion


//        #region Navigation

//        public override async void OnNavigatedTo(
//            INavigationParameters parameters)
//        {
//            base.OnNavigatedTo(parameters);

//            try
//            {
//                var mode =
//                    parameters.GetNavigationMode();

//                if (mode !=
//                        Prism.Navigation.NavigationMode.New &&
//                    mode !=
//                        Prism.Navigation.NavigationMode.Back)
//                {
//                    return;
//                }

//                if (!parameters.ContainsKey("AssetCode"))
//                    return;

//                if (parameters["AssetCode"]
//                    is not AssetCode assetCode)
//                {
//                    return;
//                }


//                if (parameters.ContainsKey("supplierId") &&
//                    parameters["supplierId"] is int supplierId)
//                {
//                    SupplierId = supplierId;
//                }
//                else
//                {
//                    SupplierId =
//                        GlobalSetting.Instance
//                            .User?
//                            .SupplierId ?? 0;
//                }


//                await LoadAssetAsync(
//                    assetCode.Asset);
//            }
//            catch (Exception ex)
//            {
//                await ShowErrorAsync(
//                    ex.Message);
//            }
//        }

//        #endregion


//        #region Load Asset

//        private async Task LoadAssetAsync(
//            string asset)
//        {
//            if (IsBusy)
//                return;

//            try
//            {
//                IsBusy = true;

//                _userDialog.ShowLoading(
//                    "Loading asset...");


//                var encodedAsset =
//                    string.IsNullOrWhiteSpace(asset)
//                        ? string.Empty
//                        : Uri.EscapeDataString(asset);


//                var result =
//                    await _apiCaller.GetAsync<
//                        ApiResponse<AssetDetails_OP>>(
//                        $"GetAssetDetails/{encodedAsset}",
//                        token:
//                            GlobalSetting.Instance.Token);


//                if (result?.StatusCode != 200)
//                {
//                    await _userDialog.AlertAsync(
//                        result?.Message ??
//                        "Unable to load asset details.",
//                        "Error",
//                        "OK");

//                    return;
//                }


//                var data = result.Data?.Data;

//                if (data == null)
//                {
//                    await _userDialog.AlertAsync(
//                        "Asset details not found.",
//                        "Information",
//                        "OK");

//                    return;
//                }


//                AssetId =
//                    data.AssetID;

//                AssetTagNumber =
//                    data.AssetNumber;

//                productCode =
//                    data.ProductCode;

//                PartNumber =
//                    data.PartNumber;

//                ServicePartNumber =
//                    data.ServicePartNumbers;

//                Description =
//                    data.Description;


//                await LoadLocationsAsync();
//            }
//            catch (Exception ex)
//            {
//                await ShowErrorAsync(
//                    ex.Message);
//            }
//            finally
//            {
//                _userDialog.HideLoading();

//                IsBusy = false;
//            }
//        }

//        #endregion


//        #region Locations

//        private async Task LoadLocationsAsync()
//        {
//            try
//            {
//                var result =
//                    await _apiCaller.GetAsync<
//                        ApiResponse<List<Location_OP>>>(
//                        $"GetLocationList/{SupplierId}",
//                        token:
//                            GlobalSetting.Instance.Token);


//                if (result?.StatusCode != 200 ||
//                    result.Data?.Data == null)
//                {
//                    return;
//                }


//                LocationModels.Clear();


//                foreach (var location
//                         in result.Data.Data)
//                {
//                    LocationModels.Add(
//                        location);
//                }
//            }
//            catch (Exception ex)
//            {
//                System.Diagnostics.Debug.WriteLine(
//                    $"[AssetDetails] Location error: {ex}");
//            }
//        }

//        #endregion


//        #region Camera

//        private async Task CaptureImageAsync()
//        {
//            if (IsBusy)
//                return;

//            try
//            {
//                var permission =
//                    await Permissions.RequestAsync<
//                        Permissions.Camera>();


//                if (permission !=
//                    PermissionStatus.Granted)
//                {
//                    await _userDialog.AlertAsync(
//                        "Camera permission is required.",
//                        "Permission",
//                        "OK");

//                    return;
//                }


//                if (!MediaPicker.IsCaptureSupported)
//                {
//                    await _userDialog.AlertAsync(
//                        "Camera is not supported on this device.",
//                        "Camera",
//                        "OK");

//                    return;
//                }


//                var photo =
//                    await MediaPicker.CapturePhotoAsync();


//                if (photo == null)
//                    return;


//                CapturedImage =
//                    ImageSource.FromFile(
//                        photo.FullPath);


//                await using var stream =
//                    await photo.OpenReadAsync();


//                using var memoryStream =
//                    new MemoryStream();


//                await stream.CopyToAsync(
//                    memoryStream);


//                var originalBytes =
//                    memoryStream.ToArray();


//                var compressedBytes =
//                    _imageCompressor.CompressImage(
//                        originalBytes,
//                        30);


//                if (compressedBytes == null ||
//                    compressedBytes.Length == 0)
//                {
//                    await _userDialog.AlertAsync(
//                        "Unable to process the captured image.",
//                        "Error",
//                        "OK");

//                    return;
//                }


//                StandardImage =
//                    compressedBytes;
//            }
//            catch (Exception ex)
//            {
//                await ShowErrorAsync(
//                    $"Unable to capture image.\n\n{ex.Message}");
//            }
//        }

//        #endregion


//        #region Submit

//        private async Task SubmitAsync()
//        {
//            if (IsBusy)
//                return;


//            if (!ValidateForm())
//                return;


//            try
//            {
//                IsBusy = true;

//                _userDialog.ShowLoading(
//                    "Submitting audit...");


//                var user =
//                    GlobalSetting.Instance.User;


//                if (user == null)
//                {
//                    await ShowErrorAsync(
//                        "User session has expired.");

//                    return;
//                }


//                string? imageName = null;


//                if (StandardImage != null &&
//                    StandardImage.Length > 0)
//                {
//                    imageName =
//                        $"{AssetTagNumber}_"
//                        + $"{DateTime.Now:ddMMyyyy_HHmmss}.jpg";
//                }


//                var input =
//                    new AssetAuditDetail_IP
//                    {
//                        AssetId =
//                            AssetId,

//                        SupplierId =
//                            SupplierId,

//                        RackNumber =
//                            RackNumber.Trim(),

//                        SubSupplierCode =
//                            string.IsNullOrWhiteSpace(
//                                SubSupplierCode)
//                                ? "-"
//                                : SubSupplierCode.Trim(),

//                        SubSuppilerName =
//                            string.IsNullOrWhiteSpace(
//                                SubSupplierName)
//                                ? "-"
//                                : SubSupplierName.Trim(),

//                        Asset_Exist =
//                            SelectedItemExist ?? "-",

//                        Asset_in_Use =
//                            SelectedItemUse ?? "-",

//                        Asset_plate_Attached =
//                            SelectedItemsPlateAttc ?? "-",

//                        Asset_plate_Avaiable =
//                            SelectedItemsPlateAval ?? "-",

//                        SupplierRemark =
//                            string.IsNullOrWhiteSpace(
//                                SupplierRemark)
//                                ? "-"
//                                : SupplierRemark.Trim(),

//                        CapturedImage =
//                            imageName ?? "-",

//                        AuditedBy =
//                            user.UserId,

//                        ProgressStatus =
//                            "Verified by the Supplier"
//                    };


//                -----------------------------------------
//                Upload photo first
//                 -----------------------------------------

//                if (StandardImage != null &&
//                    imageName != null)
//                {
//                    var uploaded =
//                        await _apiService.UploadImageAsync(
//                            StandardImage,
//                            imageName,
//                            "Masters");


//                    if (!uploaded)
//                    {
//                        await _userDialog.AlertAsync(
//                            "Unable to upload asset image.",
//                            "Upload Failed",
//                            "OK");

//                        return;
//                    }
//                }


//                -----------------------------------------
//                Submit audit
//                ---------------------------------------- -

//               var result =
//                   await _apiCaller.PostAsync<
//                       AssetAuditDetail_IP,
//                       ApiResponse>(
//                       "PostAssetAuditData",
//                       input,
//                       token:
//                           GlobalSetting.Instance.Token);


//                if (result?.StatusCode == 200)
//                {
//                    await _userDialog.AlertAsync(
//                        result.Message ??
//                        "Asset audit submitted successfully.",
//                        "Success",
//                        "OK");


//                    await _navigationService
//                        .GoBackAsync();

//                    return;
//                }


//                await _userDialog.AlertAsync(
//                    result?.Message ??
//                    "Unable to submit asset audit.",
//                    "Submission Failed",
//                    "OK");
//            }
//            catch (Exception ex)
//            {
//                await ShowErrorAsync(
//                    ex.Message);
//            }
//            finally
//            {
//                _userDialog.HideLoading();

//                IsBusy = false;
//            }
//        }

//        #endregion


//        #region Validation

//        private bool ValidateForm()
//        {
//            if (string.IsNullOrWhiteSpace(
//                    RackNumber))
//            {
//                _userDialog.Alert(
//                    "Please enter Rack Number.",
//                    "Validation",
//                    "OK");

//                return false;
//            }


//            if (string.IsNullOrWhiteSpace(
//                    SelectedItemExist))
//            {
//                _userDialog.Alert(
//                    "Please select Asset Exist.",
//                    "Validation",
//                    "OK");

//                return false;
//            }


//            if (string.IsNullOrWhiteSpace(
//                    SelectedItemUse))
//            {
//                _userDialog.Alert(
//                    "Please select Asset In Use.",
//                    "Validation",
//                    "OK");

//                return false;
//            }


//            -----------------------------------------
//            Return to TKM
//             -----------------------------------------

//            if (IsReturnToTKM)
//            {
//                if (string.IsNullOrWhiteSpace(
//                        AssetLength) ||
//                    string.IsNullOrWhiteSpace(
//                        AssetHeight) ||
//                    string.IsNullOrWhiteSpace(
//                        AssetWidth) ||
//                    string.IsNullOrWhiteSpace(
//                        AssetWeight))
//                {
//                    _userDialog.Alert(
//                        "Please enter Length, Height, Width and Weight.",
//                        "Validation",
//                        "OK");

//                    return false;
//                }

//                return true;
//            }


//            -----------------------------------------
//            Normal audit
//            ---------------------------------------- -

//            if (string.IsNullOrWhiteSpace(
//                    SelectedItemsPlateAval))
//            {
//                _userDialog.Alert(
//                    "Please select Plate Available.",
//                    "Validation",
//                    "OK");

//                return false;
//            }


//            if (string.IsNullOrWhiteSpace(
//                    SelectedItemsPlateAttc))
//            {
//                _userDialog.Alert(
//                    "Please select Plate Attached.",
//                    "Validation",
//                    "OK");

//                return false;
//            }


//            return true;
//        }

//        #endregion


//        #region Back

//        private async Task GoBackAsync()
//        {
//            await _navigationService
//                .GoBackAsync();
//        }

//        #endregion


//        #region Error

//        private async Task ShowErrorAsync(
//            string message)
//        {
//            await _userDialog.AlertAsync(
//                message,
//                "Error",
//                "OK");
//        }

//        #endregion
//    }
//}
