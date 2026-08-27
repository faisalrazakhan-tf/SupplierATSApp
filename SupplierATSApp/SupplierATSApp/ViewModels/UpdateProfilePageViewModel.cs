using Acr.UserDialogs;
using CPMCD.Dotvanta.ApiCaller;
using SupplierATSApp.Models;
using SupplierATSApp.ViewModels.Base;
using SupplierATSApp.Views.Dashboard;

namespace SupplierATSApp.ViewModels
{
    public class UpdateProfilePageViewModel : ViewModelBase
    {
        private readonly INavigationService _navigationService;
        private readonly IUserDialogs _userDialog;
       //public readonly IApiService _api;
        private readonly ApiCallerService _apiServices;

        public DelegateCommand UpdateProfile { get; set; }
        public DelegateCommand BackButtonCommand { get; set; }

        public string PlantHeadName { get; set; }
        public string PlantHeadPhone { get; set; }
        public string PlantHeadEmail { get; set; }

        public string AssetPICName { get; set; }
        public string AssetPICPhone { get; set; }
        public string AssetPICEmail { get; set; }

        public string AssetSupervisorName { get; set; }
        public string AssetSupervisorPhone { get; set; }
        public string AssetSupervisorEmail { get; set; }

        public string SalesPICName { get; set; }
        public string SalesPICPhone { get; set; }
        public string SalesPICEmail { get; set; }



        public UpdateProfilePageViewModel(INavigationService navigationService, IUserDialogs dialogs, ApiCallerService apiServices) : base(navigationService)
             
        {
            _navigationService = navigationService;
            _userDialog = dialogs;
           // _api = new ApiServices();
            _apiServices = apiServices;
            UpdateProfile = new DelegateCommand(OnUpdateProfile);
            BackButtonCommand = new DelegateCommand(OnBackButtonCommand);

        }

        private void OnBackButtonCommand()
        {
            _navigationService.GoBackAsync();
        }


        private async void OnUpdateProfile()
        {
            try
            {
                if(PlantHeadName == null || PlantHeadPhone == null || PlantHeadEmail == null ||
                   AssetPICName == null || AssetPICPhone == null || AssetPICEmail == null ||
                   AssetSupervisorName == null || AssetSupervisorPhone == null || AssetSupervisorEmail == null)
                {
                    _userDialog.Alert("Please fill all fields", "Alert", "Ok");
                    return;
                }

                UpdateProfileModel_OP model = new UpdateProfileModel_OP
                {
                    SupplierId = GlobalSetting.Instance.User.SupplierId,
                    PlantHeadName = PlantHeadName,
                    PlantHeadPhone = PlantHeadPhone,
                    PlantHeadEmail = PlantHeadEmail,
                    AssetPICName = AssetPICName,
                    AssetPICPhone = AssetPICPhone,
                    AssetPICEmail = AssetPICEmail,
                    AssetSupervisorName = AssetSupervisorName,
                    AssetSupervisorPhone = AssetSupervisorPhone,
                    AssetSupervisorEmail = AssetSupervisorEmail,
                    SalesPICName = SalesPICName ?? "",
                    SalesPICPhone = SalesPICPhone ?? "",
                    SalesPICEmail = SalesPICEmail ?? "",
                    CreatedBy = GlobalSetting.Instance.User.UserId
                };
                var callapi = await _apiServices.PostAsync<UpdateProfileModel_OP, Models.ApiResponse>("PostUserProfile", model, GlobalSetting.Instance.Token);
                if (callapi.StatusCode == 200)
                {
                    _userDialog.Alert("Profile Updated Successfully", "Success", "Ok");
                    _navigationService.NavigateAsync(nameof(HomePage));
                }
                else
                {
                    _userDialog.Alert("Failed to update profile", "Error", "Ok");
                }
            }
            catch (Exception ex)
            {
                _userDialog.Alert(ex.Message + ex.StackTrace, "Error", "Ok");
            }
        }
    }
}
