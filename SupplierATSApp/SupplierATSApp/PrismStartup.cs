using Acr.UserDialogs;
using CPMCD.Dotvanta.ApiCaller;
using CPMCD.Dotvanta.ApiCaller.Models;
using SupplierATSApp.Helpers;
using SupplierATSApp.Models;
using SupplierATSApp.Service.Interface;
using SupplierATSApp.Services;
using SupplierATSApp.Services.Base;
using SupplierATSApp.Services.Interface;
using SupplierATSApp.ViewModels;
using SupplierATSApp.Views;
using SupplierATSApp.Views.Dashboard;
using System.Buffers.Text;

namespace SupplierATSApp;

internal static class PrismStartup
{
    public static void Configure(PrismAppBuilder builder)
    {

        builder.RegisterTypes(RegisterTypes).OnAppStart("NavigationPage/LoginPage");
    }

    private static void RegisterTypes(IContainerRegistry containerRegistry)
    {
        var apiConfig = new ApiCallerConfig
        {
            BaseUrl = GlobalSetting.Instance.BaseEndpoint,
            TimeoutMinutes = 5,
            ApplicationType = "android"
        };

        containerRegistry.RegisterInstance(apiConfig);
        containerRegistry.RegisterSingleton<ApiCallerService>(() =>
        {
            return new ApiCallerService(apiConfig);
        });

        containerRegistry.RegisterForNavigation<MainPage>().RegisterInstance(SemanticScreenReader.Default);

#if ANDROID
        containerRegistry.RegisterInstance(UserDialogs.Instance);
        containerRegistry.RegisterSingleton<IPackageManagerService, Platforms.Android.PackageManagerService>();
        containerRegistry.RegisterSingleton<IImageCompressor, Platforms.Android.ImageCompressor>();
#endif
        containerRegistry.RegisterSingleton<IApiService, ApiServices>();
        containerRegistry.RegisterSingleton<IPopupService, PopupService>();


        containerRegistry.RegisterForNavigation<LoginPage, LoginPageViewModel>(); //D
        containerRegistry.RegisterForNavigation<ApplicationProfilePage, ApplicationProfilePageViewModel>();//D
        containerRegistry.RegisterForNavigation<UpdateProfilePage, UpdateProfilePageViewModel>();
        containerRegistry.RegisterForNavigation<HomePage, HomePageViewModel>(); //D
        containerRegistry.RegisterForNavigation<ProfilePage, ProfilePageViewModel>();
        containerRegistry.RegisterForNavigation<RegistrationPage, RegistrationPageViewModel>();
        containerRegistry.RegisterForNavigation<ProductListPage, ProductListPageViewModel>();
        containerRegistry.RegisterForNavigation<AssetListPage, AssetListPageViewModel>();
        containerRegistry.RegisterForNavigation<AssetDetailsPage, AssetDetailsPageViewModel>();
        containerRegistry.RegisterForNavigation<ReportPage, ReportPageViewModel>();
        containerRegistry.RegisterForNavigation<ApprovalPurchaseAsstList, ApprovalPurchaseAsstListViewModel>();
        containerRegistry.RegisterForNavigation<ApprovalPurchaseAsstListLast, ApprovalPurchaseAsstListLastViewModel>();
        containerRegistry.RegisterForNavigation<ResetPasswordPage, ResetPasswordPageViewModel>();

        containerRegistry.RegisterForNavigation<SupplierListPage, SupplierListPageViewModel>();
        containerRegistry.RegisterForNavigation<SupplierListForFinaceAudit, SupplierListForFinaceAuditViewModel>();
    }
}
