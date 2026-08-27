using CPMCD.Dotvanta.ApiCaller;
using SupplierATSApp.Helpers;
using SupplierATSApp.Models;
using SupplierATSApp.Services;
using SupplierATSApp.Services.Interface;
using SupplierATSApp.ViewModels.Base;
using SupplierATSApp.Views;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace SupplierATSApp.ViewModels
{
    public class HomePageViewModel : ViewModelBase
    {
        #region Constants

        private const int ROLE_FINANCE = 1;
        private const int ROLE_PURCHASE = 2;
        private const int ROLE_SUPPLIER = 3;

        #endregion

        #region Fields

        private readonly IPopupService _popupService;
        private readonly ApiCallerService _apiCaller;
        private readonly INavigationService _nav;

        private string _supplierName = string.Empty;

        #endregion

        #region Properties

        public ObservableCollection<HomePageItemModel_OP> HomePageItems { get; }
            = new();

        public string SupplierName
        {
            get => _supplierName;
            set => SetProperty(ref _supplierName, value);
        }

        public ICommand HomeItemTappedCommand { get; }

        public ICommand ShowProfileCommand { get; }

        public ICommand LogoutCommand { get; }

        #endregion

        #region Constructor

        public HomePageViewModel(
            INavigationService navigationService,
            IPopupService popupService,
            ApiCallerService apiCallerService)
            : base(navigationService)
        {
            _nav = navigationService
                ?? throw new ArgumentNullException(nameof(navigationService));

            _popupService = popupService
                ?? throw new ArgumentNullException(nameof(popupService));

            _apiCaller = apiCallerService
                ?? throw new ArgumentNullException(nameof(apiCallerService));

            HomeItemTappedCommand =
                new Command<HomePageItemModel_OP>(async item =>
                    await OnItemTappedAsync(item));

            ShowProfileCommand =
                new Command(async () =>
                    await ShowProfilePopupAsync());

            LogoutCommand =
                new Command(async () =>
                    await LogoutAsync());

            Initialize();
        }

        #endregion

        #region Initialization

        private void Initialize()
        {
            var user = GlobalSetting.Instance.User;

            if (user == null)
            {
                SupplierName = "Welcome";
                return;
            }

            SupplierName = GetDisplayName(user);

            HomePageItems.Clear();

            foreach (var item in BuildMenu(user.RoleId))
            {
                HomePageItems.Add(item);
            }
        }

        private static string GetDisplayName(dynamic user)
        {
            if (!string.IsNullOrWhiteSpace(user.SupplierName))
                return user.SupplierName;

            return user.RoleId switch
            {
                ROLE_PURCHASE => "Purchase Team",
                ROLE_FINANCE => "Finance Team",
                ROLE_SUPPLIER => "Supplier Team",
                _ => "Welcome"
            };
        }

        #endregion

        #region Profile

        private async Task ShowProfilePopupAsync()
        {
            try
            {
                var user = GlobalSetting.Instance.User;

                if (user == null)
                    return;

                var response =
                    await _apiCaller.GetAsync<ApiResponse<List<Location_OP>>>(
                        $"GetLocationList/{user.SupplierId}",
                        token: GlobalSetting.Instance.Token);

                var location = response?.Data?.Data?.FirstOrDefault();

                if (location == null)
                    return;

                var popup = new ProfilePopup(location);

                await _popupService.ShowPopupAsync(popup);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"[HomePage] Profile error: {ex}");
            }
        }

        #endregion

        #region Navigation

        private async Task OnItemTappedAsync(HomePageItemModel_OP? item)
        {
            if (item == null)
                return;

            try
            {
                switch (item.ImageString)
                {
                    case "registeraudit.png":
                        await _nav.NavigateAsync(
                            nameof(RegistrationPage));
                        break;

                    case "report.png":
                        await _nav.NavigateAsync(
                            nameof(ReportPage));
                        break;

                    case "revalidateaudit.png":
                        await HandleRevalidateAsync(item);
                        break;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"[HomePage] Navigation error: {ex}");
            }
        }

        private async Task HandleRevalidateAsync(
            HomePageItemModel_OP item)
        {
            var user = GlobalSetting.Instance.User;

            if (user == null)
                return;

            if (user.RoleId == ROLE_SUPPLIER)
            {
                await _nav.NavigateAsync(
                    nameof(ProductListPage));

                return;
            }

            switch (item.MenuItem)
            {
                case "Asset Audit Approval":

                    await _nav.NavigateAsync(
                        nameof(SupplierListPage));

                    break;

                case "TKM Asset Audit":

                    await _nav.NavigateAsync(
                        nameof(SupplierListForFinaceAudit));

                    break;
            }
        }

        #endregion

        #region Logout

        private async Task LogoutAsync()
        {
            try
            {
                GlobalSetting.Instance.Token = string.Empty;
                GlobalSetting.Instance.User = null;

                await _nav.GoBackAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"[HomePage] Logout error: {ex}");
            }
        }

        #endregion

        #region Menu

        private List<HomePageItemModel_OP> BuildMenu(int role)
        {
            var background = Color.FromArgb("#F8FAFC");

            return role switch
            {
                ROLE_FINANCE => new List<HomePageItemModel_OP>
                {
                    CreateItem(
                        "Asset Audit Approval",
                        "Supplier asset confirmation audit details",
                        "revalidateaudit.png",
                        background),

                    CreateItem(
                        "TKM Asset Audit",
                        "Supplier asset confirmation audit",
                        "revalidateaudit.png",
                        background),

                    CreateItem(
                        "Register New Asset",
                        "Register new asset details",
                        "registeraudit.png",
                        background)
                },

                ROLE_PURCHASE => new List<HomePageItemModel_OP>
                {
                    CreateItem(
                        "Asset Audit Approval",
                        "Supplier asset confirmation audit details",
                        "revalidateaudit.png",
                        background)
                },

                ROLE_SUPPLIER => new List<HomePageItemModel_OP>
                {
                    CreateItem(
                        "Asset Audit",
                        "Supplier asset confirmation audits",
                        "revalidateaudit.png",
                        background),

                    CreateItem(
                        "Register New Asset",
                        "Register new asset details",
                        "registeraudit.png",
                        background),

                    CreateItem(
                        "Audit Report",
                        "View asset audit report",
                        "report.png",
                        background)
                },

                _ => new List<HomePageItemModel_OP>()
            };
        }

        private static HomePageItemModel_OP CreateItem(
            string title,
            string description,
            string image,
            Color background)
        {
            return new HomePageItemModel_OP
            {
                MenuItem = title,
                Description = description,
                ImageString = image,
                backgroundcolor = background
            };
        }

        #endregion
    }
}

//using CPMCD.Dotvanta.ApiCaller;
//using SupplierATSApp.Helpers;
//using SupplierATSApp.Models;

//using SupplierATSApp.Services;
//using SupplierATSApp.Services.Interface;
//using SupplierATSApp.ViewModels.Base;
//using SupplierATSApp.Views;
//using System.Collections.Generic;
//using System.Threading.Tasks;
//using System.Windows.Input;

//namespace SupplierATSApp.ViewModels
//{
//    public class HomePageViewModel : ViewModelBase
//    {
//        #region Constants
//        private const string BG = "#F5F5F5";
//        private const int ROLE_FINANCE = 1;
//        private const int ROLE_PURCHASE = 2;
//        private const int ROLE_SUPPLIER = 3;
//        #endregion

//        #region Fields
//        private readonly IPopupService _popupService;

//        private readonly IApiService _api = new ApiServices();
//        private readonly ApiCallerService _apiCaller;
//        private readonly INavigationService _nav;
//        private string _supplierName;
//        #endregion

//        #region Properties
//        public List<HomePageItemModel_OP> HomePageItems { get; private set; }
//        public string SupplierName
//        {
//            get => _supplierName;
//            set => SetProperty(ref _supplierName, value);
//        }

//        public DelegateCommand<HomePageItemModel_OP> HomeItemTappedCommand { get; }
//        #endregion

//        #region Constructor
//        public HomePageViewModel(INavigationService navigationService, IPopupService popupService, ApiCallerService apiCallerService) : base(navigationService)
//        {
//            _nav = navigationService;
//            _apiCaller = apiCallerService;
//            HomeItemTappedCommand = new DelegateCommand<HomePageItemModel_OP>(OnItemTapped);

//            InitSupplierName();
//            _ = LoadDataAsync();
//            _popupService = popupService;
//            ShowProfileCommand = new Command(async () => await ShowProfilePopup());
//            LogoutCommand = new DelegateCommand(async () => await LogoutAsync());
//        }
//        #endregion
//        public ICommand ShowProfileCommand { get; }
//        public DelegateCommand LogoutCommand { get; }
//        private async Task ShowProfilePopup()
//        {
//            try
//            {
//                var res = await _apiCaller.GetAsync<ApiResponse<List<Location_OP>>>($"GetLocationList/{GlobalSetting.Instance.User.SupplierId}", token: GlobalSetting.Instance.Token);

//                if (res?.Data != null)
//                {
//                    var loc = res.Data.Data.FirstOrDefault();

//                    if (loc != null)
//                    {
//                        var popup = new ProfilePopup(loc);
//                        await _popupService.ShowPopupAsync(popup);
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                System.Diagnostics.Debug.WriteLine(ex.Message);
//            }
//        }

//        private async Task LogoutAsync()
//        {
//            GlobalSetting.Instance.Token = string.Empty;
//            GlobalSetting.Instance.User = null;

//            await _navigationService.GoBackAsync();
//        }

//        #region Init
//        private void InitSupplierName()
//        {
//            var user = GlobalSetting.Instance.User;

//            SupplierName = string.IsNullOrWhiteSpace(user.SupplierName) ? user.RoleId switch
//            {
//                ROLE_PURCHASE => "Purchase Team",
//                ROLE_FINANCE => "Finance Team",
//                ROLE_SUPPLIER => $"Supplier Team + {user.SupplierName}"
//            } : user.SupplierName;
//        }
//        #endregion

//        #region Command Handler
//        private async void OnItemTapped(HomePageItemModel_OP item)
//        {
//            if (item == null) return;

//            try
//            {
//                await (item.ImageString switch
//                {
//                    "registeraudit.png" => _nav.NavigateAsync(nameof(RegistrationPage)),
//                    "report.png" => _nav.NavigateAsync(nameof(ReportPage)),
//                    "revalidateaudit.png" => HandleRevalidateAsync(item),
//                    _ => Task.CompletedTask
//                });
//            }
//            catch (Exception ex)
//            {
//                System.Diagnostics.Debug.WriteLine($"[HomePage] Navigation error: {ex.Message}");
//            }
//        }

//        private Task HandleRevalidateAsync(HomePageItemModel_OP item)
//        {
//            var role = GlobalSetting.Instance.User.RoleId;

//            if (role == ROLE_SUPPLIER)
//                return _nav.NavigateAsync(nameof(ProductListPage));

//            return item.MenuItem switch
//            {
//                "Asset Audit Approval" => _nav.NavigateAsync(nameof(SupplierListPage)),
//                "TKM Asset Audit" => _nav.NavigateAsync(nameof(SupplierListForFinaceAudit)),
//                _ => Task.CompletedTask
//            };
//        }
//        #endregion

//        #region Data
//        private async Task LoadDataAsync()
//        {
//            HomePageItems = BuildMenu(GlobalSetting.Instance.User.RoleId);
//            RaisePropertyChanged(nameof(HomePageItems));

//            try
//            {
//                await _apiCaller.GetAsync<ApiResponse<List<Location_OP>>>($"GetLocationList/{GlobalSetting.Instance.User.SupplierId}", token: GlobalSetting.Instance.Token);
//            }
//            catch { /* silent fail */ }
//        }

//        private List<HomePageItemModel_OP> BuildMenu(int role)
//        {
//            var bg = Color.Parse(BG);

//            return role switch
//            {
//                ROLE_FINANCE => new()
//                {
//                    Item("Asset Audit Approval","Supplier Asset confirmation Audit details","revalidateaudit.png",bg),
//                    Item("TKM Asset Audit","Supplier Asset confirmation Audit","revalidateaudit.png",bg),
//                    Item("Register New Asset","Register new asset details.","registeraudit.png",bg)
//                },

//                ROLE_PURCHASE => new()
//                {
//                    Item("Asset Audit Approval","Supplier Asset confirmation Audit details","revalidateaudit.png",bg)
//                },

//                ROLE_SUPPLIER => new()
//                {
//                    Item("Asset Audit","Supplier Asset confirmation Audits","revalidateaudit.png",bg),
//                    Item("Register New Asset","Register new asset details.","registeraudit.png",bg),
//                    Item("Audit Report","View Asset Audit report","report.png",bg)
//                },

//                _ => new()
//            };
//        }

//        private static HomePageItemModel_OP Item(string menu, string desc, string img, Color bg) => new()
//        {
//            MenuItem = menu,
//            Description = desc,
//            ImageString = img,
//            backgroundcolor = bg
//        };
//        #endregion
//    }
//}
