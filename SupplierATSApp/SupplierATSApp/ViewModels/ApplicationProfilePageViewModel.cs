using Acr.UserDialogs;
using SupplierATSApp.Models;
using SupplierATSApp.ViewModels.Base;
using System;
using System.Threading.Tasks;

namespace SupplierATSApp.ViewModels
{
    public class ApplicationProfilePageViewModel : ViewModelBase
    {
        #region Fields
        private readonly IUserDialogs _userDialogs;
        private string _companyName;
        #endregion

        #region Properties
        public string CompanyName
        {
            get => _companyName;
            set => SetProperty(ref _companyName, value);
        }
        #endregion

        #region Commands
        public DelegateCommand UpdateCommand { get; }
        #endregion

        #region Constructor
        public ApplicationProfilePageViewModel(INavigationService navigationService,IUserDialogs userDialogs) : base(navigationService)
        {
            _userDialogs = userDialogs ?? throw new ArgumentNullException(nameof(userDialogs));
            UpdateCommand = new DelegateCommand(async () => await HandleUpdateCommandAsync());
        }
        #endregion

        #region Command Handlers
        private async Task HandleUpdateCommandAsync()
        {
            try
            {
                await _navigationService.NavigateAsync("UpdateProfilePage");
            }
            catch (Exception ex)
            {
                _userDialogs.Alert(ex.Message, "Error", "OK");
            }
        }
        #endregion

        #region Navigation
        public override void OnNavigatedTo(INavigationParameters parameters)
        {
            base.OnNavigatedTo(parameters);

            if (parameters.GetNavigationMode() == Prism.Navigation.NavigationMode.New)
            {
                LoadUserProfile();
            }
        }
        #endregion

        #region Private Methods
        private void LoadUserProfile()
        {
            CompanyName = GlobalSetting.Instance.User?.SupplierName ?? "N/A";
            RaisePropertyChanged(nameof(CompanyName));

        }
        #endregion
    }
}
