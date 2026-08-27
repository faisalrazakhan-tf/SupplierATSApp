using Acr.UserDialogs;
using SupplierATSApp.Models;
using SupplierATSApp.Services.Interface;
using SupplierATSApp.ViewModels.Base;
using SupplierATSApp.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CPMCD.Dotvanta.ApiCaller;
using SupplierATSApp.Models;

namespace SupplierATSApp.ViewModels
{
    public class ResetPasswordPageViewModel : ViewModelBase
    {
        private readonly INavigationService _navigationService;
        private readonly IUserDialogs _userDialogs;
        private readonly IApiService _apiService;
        private readonly ApiCallerService _apiCaller;
        public string UserID { get; set; }
        public string CurrentPassword { get; set; }
        public string NewPassword { get; set; }
        public DelegateCommand SubmitCommand { get; set; }
        public ResetPasswordPageViewModel(INavigationService navigationService, IUserDialogs userDialogs, IApiService apiService, ApiCallerService apiCaller) : base(navigationService)
        {
            _navigationService = navigationService;
            _userDialogs = userDialogs;
            _apiService = apiService;
            _apiCaller = apiCaller;
            SubmitCommand = new DelegateCommand(SubmitCommandHandler);
        }
        private async void SubmitCommandHandler()
        {
            try
            {
                _userDialogs.ShowLoading("Resetting Password....", MaskType.Gradient);

                if (string.IsNullOrEmpty(UserID) || string.IsNullOrEmpty(CurrentPassword) || string.IsNullOrEmpty(NewPassword))
                {
                    await _userDialogs.AlertAsync("Please enter all required fields!", "Warning", "Ok");
                    return;
                }

                if (NewPassword == CurrentPassword)
                {
                    await _userDialogs.AlertAsync("New password must be different from current password.", "Warning", "Ok");
                    return;
                }

                if (NewPassword.Length < 6)
                {
                    await _userDialogs.AlertAsync("New password must be at least 6 characters long.", "Warning", "Ok");
                    return;
                }

                // Encrypt passwords before sending
                ResetPasswordModel_IP input = new ResetPasswordModel_IP
                {
                    UserId = UserID,
                    CurrentPassword = AesEncryptionHelper.Encrypt(CurrentPassword),
                    NewPassword = AesEncryptionHelper.Encrypt(NewPassword)
                };
                var result = await _apiCaller.PostAsync<ResetPasswordModel_IP, ApiResponse>("PostResetPassword", input);

                if (result.StatusCode == 200)
                {
                    await _userDialogs.AlertAsync("Password reset successfully!", "Success", "Ok");

                    UserID = string.Empty;
                    CurrentPassword = string.Empty;
                    NewPassword = string.Empty;

                    await _navigationService.GoBackToRootAsync();
                }
                else if (result.StatusCode == 401)
                {
                    await _userDialogs.AlertAsync("Current password is incorrect.", "Error", "Ok");
                }
                else
                {
                    await _userDialogs.AlertAsync(
                        result?.Message ?? "Failed to reset password. Please try again.",
                        "Error",
                        "Ok"
                    );
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Password Reset Error: {ex}");
                await _userDialogs.AlertAsync("An error occurred. Please try again later.", "Error", "Ok");
            }
            finally
            {
                _userDialogs.HideLoading();
            }
        }

        private string ConvertToHex(string input)
        {
            StringBuilder hexOutput = new StringBuilder("0x");

            foreach (char c in input)
            {
                // Convert each character to hex, add "00" in between characters
                hexOutput.AppendFormat("{0:X2}00", Convert.ToInt32(c));
            }

            return hexOutput.ToString();
        }
    }
}

