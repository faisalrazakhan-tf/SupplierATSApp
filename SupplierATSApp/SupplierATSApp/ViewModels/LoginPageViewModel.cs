using Acr.UserDialogs;
using CPMCD.Dotvanta.ApiCaller;
using CPMCD.Dotvanta.ApiCaller.Models;
using Newtonsoft.Json.Linq;
using SupplierATSApp.Models;
using SupplierATSApp.Services.Interface;
using SupplierATSApp.ViewModels.Base;
using SupplierATSApp.Views.Dashboard;
using System.Text.RegularExpressions;
using ApiResponse = SupplierATSApp.Models.ApiResponse;

namespace SupplierATSApp.ViewModels
{
    public class LoginPageViewModel : ViewModelBase
    {
        #region Propert

        //Configuration
        private readonly IApiService _apiservice;
        private readonly IUserDialogs _userDialogs;

        //Veriable
        private bool _Visable_Email_Panel;
        public bool Visable_Email_Panel
        {
            get => _Visable_Email_Panel;
            set => SetProperty(ref _Visable_Email_Panel, value);
        }

        private bool _Visable_Otp_Panel;
        public bool Visable_Otp_Panel
        {
            get => _Visable_Otp_Panel;
            set => SetProperty(ref _Visable_Otp_Panel, value);
        }

        private string _Emailid;
        public string Emailid
        {
            get => _Emailid;
            set => SetProperty(ref _Emailid, value);
        }

        private string _Otp;
        public string Otp
        {
            get => _Otp;
            set => SetProperty(ref _Otp, value);
        }

        private string _first_Otp_Number;
        public string First_Otp_Number
        {
            get => _first_Otp_Number;
            set => SetProperty(ref _first_Otp_Number, value);
        }
        private string _second_Otp_Number;
        public string Second_Otp_Number
        {
            get => _second_Otp_Number;
            set => SetProperty(ref _second_Otp_Number, value);
        }

        private string _third_Otp_Number;
        public string Third_Otp_Number
        {
            get => _third_Otp_Number;
            set => SetProperty(ref _third_Otp_Number, value);
        }
        private string _fourth_Otp_Number;
        public string Fourth_Otp_Number
        {
            get => _fourth_Otp_Number;
            set => SetProperty(ref _fourth_Otp_Number, value);
        }
        private string _fiveth_Otp_Number;
        public string Fiveth_Otp_Number
        {
            get => _fiveth_Otp_Number;
            set => SetProperty(ref _fiveth_Otp_Number, value);
        }
        private string _sixth_Otp_Number;
        public string Sixth_Otp_Number
        {
            get => _sixth_Otp_Number;
            set => SetProperty(ref _sixth_Otp_Number, value);
        }


        //Delegate Command
        public DelegateCommand Send_OTP_Command { get; set; }
        public DelegateCommand Resend_OTP_Command { get; set; }
        public DelegateCommand LoginCommand { get; set; }

        //Modules
        private UserMaster_OP _model;
        public UserMaster_OP UserModel
        {
            get => _model;
            set => SetProperty(ref _model, value);
        }
        #endregion
        private readonly ApiCallerService _apiCaller;
        public LoginPageViewModel(INavigationService navigationService, IApiService apiService, IUserDialogs userDialogs, ApiCallerService apiCaller) : base(navigationService)
        {
            _apiservice = apiService;
            _userDialogs = userDialogs;
            _apiCaller = apiCaller;

            Visable_Email_Panel = true;
            RaisePropertyChanged(nameof(Visable_Email_Panel));
            Send_OTP_Command = new DelegateCommand(SendOtpAsync);
            Resend_OTP_Command = new DelegateCommand(SendOtpAsync);
            LoginCommand = new DelegateCommand(LoginCommandHandlerAsync);
        }

        public override void OnNavigatedTo(INavigationParameters parameters)
        {
            base.OnNavigatedTo(parameters);
            ResetFields();
        }

        private async void LoginCommandHandlerAsync()
        {
            try
            {
                _userDialogs.ShowLoading("Logging in...");
                var combinedOtp = $"{First_Otp_Number}{Second_Otp_Number}{Third_Otp_Number}{Fourth_Otp_Number}{Fiveth_Otp_Number}{Sixth_Otp_Number}";
                Otp = combinedOtp;
                if (Otp.Length != 6)
                {
                   await _userDialogs.AlertAsync("Please enter a valid 6-digit OTP.", "Validation Error", "OK");
                    return;
                }

                var model = new LoginRequest { Email = Emailid, Otp = Otp };
                var result = await _apiCaller.PostAsync<LoginRequest, ApiResponse>("VerifyOtp", model, null);
                if (result == null)
                {
                    await _userDialogs.AlertAsync("Failed to verify OTP.", "Null", "OK");
                    return;
                }

                if (result.StatusCode == 200)
                {
                    _userDialogs.Toast(result.Message);
                    var loginResponse = ((JObject)result.Data.Data).ToObject<LoginResponse>();
                    GlobalSetting.Instance.Token = loginResponse.Token;
                    UserModel = loginResponse.User;
                    GlobalSetting.Instance.User = UserModel;
                    await _navigationService.NavigateAsync(nameof(HomePage));
                }
                else
                {
                    await _userDialogs.AlertAsync(result.Message, "Failed", "OK");
                }

            }
            catch (Exception ex)
            {
                await _userDialogs.AlertAsync(ex.Message + "\n" + ex.StackTrace, "SendOtpAsync", "Ok");
            }
            finally
            {
                _userDialogs.HideLoading();
            }
        }

        private async void SendOtpAsync()
        {
            try
            {
                _userDialogs.ShowLoading("Sending OTP...");

                var emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
                if (string.IsNullOrWhiteSpace(Emailid))
                {
                   await _userDialogs.AlertAsync("Email is required.", "Validation Error", "OK");
                    return;
                }
                if (!emailRegex.IsMatch(Emailid))
                {
                    await _userDialogs.AlertAsync("Invalid email format.", "Validation Error", "OK");
                    return;
                }
                var model = new LoginEmailRequest { Email = Emailid };
                var response = await _apiCaller.PostAsync<LoginEmailRequest, ApiResponse>("SendOtp", model, null);
                if (response == null)
                {
                    await _userDialogs.AlertAsync("Failed to send OTP.", "Nullable", "OK");
                    return;
                }
                if (response.StatusCode == 200)
                {
                    _userDialogs.Toast(response.Message);
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        Visable_Otp_Panel = true;
                        RaisePropertyChanged(nameof(Visable_Otp_Panel));
                        Visable_Email_Panel = false;
                        RaisePropertyChanged(nameof(Visable_Email_Panel));
                    });
                }
                else
                {
                    await _userDialogs.AlertAsync(response.Message, "Failed", "OK");
                }

            }
            catch (Exception ex)
            {
                await _userDialogs.AlertAsync(ex.Message + "\n" + ex.StackTrace, "SendOtpAsync", "Ok");
            }
            finally
            {
                _userDialogs.HideLoading();
            }
        }

        public void ResetFields()
        {
            Emailid = string.Empty;
            Otp = string.Empty;

            First_Otp_Number = string.Empty;
            Second_Otp_Number = string.Empty;
            Third_Otp_Number = string.Empty;
            Fourth_Otp_Number = string.Empty;
            Fiveth_Otp_Number = string.Empty;
            Sixth_Otp_Number = string.Empty;

            Visable_Email_Panel = true;
            Visable_Otp_Panel = false;

            RaisePropertyChanged(nameof(Emailid));
            RaisePropertyChanged(nameof(Otp));

            RaisePropertyChanged(nameof(First_Otp_Number));
            RaisePropertyChanged(nameof(Second_Otp_Number));
            RaisePropertyChanged(nameof(Third_Otp_Number));
            RaisePropertyChanged(nameof(Fourth_Otp_Number));
            RaisePropertyChanged(nameof(Fiveth_Otp_Number));
            RaisePropertyChanged(nameof(Sixth_Otp_Number));

            RaisePropertyChanged(nameof(Visable_Email_Panel));
            RaisePropertyChanged(nameof(Visable_Otp_Panel));
        }
    }
}
