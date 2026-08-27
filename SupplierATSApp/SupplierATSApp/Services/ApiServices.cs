using Newtonsoft.Json;
using SupplierATSApp.Models;
using SupplierATSApp.Services.Base;
using SupplierATSApp.Services.Interface;
using System.Net.Http.Headers;
using System.Text.Json;
using static SupplierATSApp.ViewModels.ApprovalPurchaseAsstListLastViewModel;

namespace SupplierATSApp.Services
{
    public class ApiServices : IApiService
    {
        private readonly IRequestProvider _requestProvider;
        private static readonly HttpClient client = new HttpClient();
        private readonly JsonSerializerOptions _jsonOptions;

        public ApiServices()
        {
            IRequestProvider provider = new RequestProvider();
            _requestProvider = provider;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
        }

        #region Only 1 Refrence
        #region Login
        public async Task<ApiResponse> LoginWithOtp(LoginEmailRequest request)
        {

            string url = GlobalSetting.Instance.BaseEndpoint;
            string path = "SendOtp";
            ApiResponse result = null;
            var uri = url + path;
            try
            {
                result = await _requestProvider.PostAsync<LoginEmailRequest, ApiResponse>(uri, request);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
            return result;

        }
        public async Task<ApiResponse> VerifyOtp(LoginRequest request)
        {
            string url = GlobalSetting.Instance.BaseEndpoint;
            string path = "VerifyOtp";
            ApiResponse result = null;
            var uri = url + path;

            try
            {
                result = await _requestProvider.PostAsync<LoginRequest, ApiResponse>(uri, request);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
            return result;
        }
        public async Task<ApiResponse> PostResetPassword(ResetPasswordModel_IP request)
        {
            string url = GlobalSetting.Instance.BaseEndpoint;
            string path = "PostResetPassword";
            ApiResponse result = null;
            var uri = url + path;
            try
            {
                result = await _requestProvider.PostAsync<ResetPasswordModel_IP, ApiResponse>(uri, request);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
            return result;
        }
        public async Task<ApiResponse> GetProfileData(int SupplierId)
        {
            string url = GlobalSetting.Instance.BaseEndpoint;
            string path = $"GetUserProfile?Id={SupplierId}";
            ApiResponse result = null;
            var uri = url + path;

            try
            {
                result = await _requestProvider.GetAsync<ApiResponse>(uri, token: GlobalSetting.Instance.Token);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }

            return result;
        }
        public async Task<ApiResponse> PostUserProfile(UpdateProfileModel_OP request)
        {
            string url = GlobalSetting.Instance.BaseEndpoint;
            string path = "PostUserProfile";
            ApiResponse result = null;
            var uri = url + path;
            try
            {
                result = await _requestProvider.PostAsync<UpdateProfileModel_OP, ApiResponse>(uri, request, token: GlobalSetting.Instance.Token);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
            return result;
        }
        public async Task<ApiResponse> GetUserProfile(int UserId)
        {
            string url = GlobalSetting.Instance.BaseEndpoint;
            string path = $"GetUserUpdateData?Id={UserId}";
            ApiResponse result = null;
            var uri = url + path;
            try
            {
                result = await _requestProvider.GetAsync<ApiResponse>(uri, token: GlobalSetting.Instance.Token);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
            return result;
        }
        #endregion

        #region Register Asset
        public async Task<ApiResponse> PostRegisterAsset(SupplierAssetModel_IP request)
        {
            string url = GlobalSetting.Instance.BaseEndpoint;
            string path = "PostAssetRegistration";
            ApiResponse result = null;

            var uri = url + path;
            try
            {
                result = await _requestProvider.PostAsync<SupplierAssetModel_IP, ApiResponse>(uri, request, token: GlobalSetting.Instance.Token);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
            return result;
        }
        public async Task<ApiResponse> RegisterAssetByFinace(SupplierAssetModel_IP request)
        {
            string url = GlobalSetting.Instance.BaseEndpoint;
            string path = "RegisterAssetByFinace";
            ApiResponse result = null;

            var uri = url + path;
            try
            {
                result = await _requestProvider.PostAsync<SupplierAssetModel_IP, ApiResponse>(uri, request, token: GlobalSetting.Instance.Token);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
            return result;
        }
        #endregion

        #region Select Product Data
        public async Task<ApiResponse<List<ProductCode_OP>>> GetProductList()
        {
            string url = GlobalSetting.Instance.BaseEndpoint;
            string path = "GetProductCodeList";
            ApiResponse<List<ProductCode_OP>> result = null;

            var uri = url + path;
            try
            {
                result = await _requestProvider.GetAsync<ApiResponse<List<ProductCode_OP>>>(uri, token: GlobalSetting.Instance.Token);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
            return result;
        }
        #endregion

        //Get Product and Asset List
        public async Task<ProductAssetResponse> GetProductAssList(int supplierId)
        {
            string url = GlobalSetting.Instance.BaseEndpoint;
            //string path = $"assets/{supplierId}";
            string path = $"assets";
            ProductAssetResponse result = null;

            var uri = url + path;
            try
            {
                result = await _requestProvider.GetAsync<ProductAssetResponse>(uri, token: GlobalSetting.Instance.Token);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
            return result;
        }
        //Get Product and Asset List for finacne
        public async Task<ProductAssetResponse> GetProductAssListForFinace(int supplierId)
        {
            string url = GlobalSetting.Instance.BaseEndpoint;
            //string path = $"assets/{supplierId}";
            string path = $"assetsfin/{supplierId}";
            ProductAssetResponse result = null;

            var uri = url + path;
            try
            {
                result = await _requestProvider.GetAsync<ProductAssetResponse>(uri, token: GlobalSetting.Instance.Token);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
            return result;
        }
        //Get Asset Detials
        public async Task<AssetDetails_OP> GetAssetDetails(string assetNumber)
        {
            string url = GlobalSetting.Instance.BaseEndpoint;
            if (!string.IsNullOrEmpty(assetNumber) && assetNumber.Contains("/"))
            {
                assetNumber = Uri.EscapeDataString(assetNumber);
            }
            string path = $"GetAssetDetails/{assetNumber}";
            var uri = url + path;

            try
            {
                var response = await _requestProvider.GetAsync<ApiResponse<AssetDetails_OP>>(uri, token: GlobalSetting.Instance.Token);
                return response?.Data;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }
        //Insert Bulk Asset Audit
        public async Task<ApiResponse> PostBulkAssetAuditData(List<AssetAuditDetail_IP> model)
        {
            var response = new ApiResponse();

            if (model == null || !model.Any())
            {
                response.StatusCode = 400;
                response.Message = "No asset audit data provided.";
                return response;
            }

            string url = GlobalSetting.Instance.BaseEndpoint;
            string path = "PostBulkAssetVerify";
            var uri = url + path;

            try
            {
                response = await _requestProvider.PostAsync<List<AssetAuditDetail_IP>, ApiResponse>(uri, model, token: GlobalSetting.Instance.Token);
            }
            catch (Exception ex)
            {
                response.StatusCode = 500;
                response.Message = "An error occurred while sending the asset audit data.";
                response.Data = new { error = ex.Message };
            }

            return response;
        }

        #region Getting Image
        public async Task<ImageSource> GetImageFromServer(string imageName, string ImagePath)
        {
            string url = GlobalSetting.Instance.BaseEndpoint;
            string path = "FetchImage";

            var uri = url + path;

            try
            {
                string localFilePath = Path.Combine(FileSystem.AppDataDirectory, imageName);
                if (File.Exists(localFilePath))
                {
                    return ImageSource.FromFile(localFilePath);
                }
                var payload = new
                {
                    imageName = imageName,
                    ImagePath = ImagePath // Add the new parameter
                };
                var content = new StringContent(JsonConvert.SerializeObject(payload), System.Text.Encoding.UTF8, "application/json");
                var client = new HttpClient();
                var response = await client.PostAsync(uri, content);
                if (response.IsSuccessStatusCode)
                {
                    var stream = await response.Content.ReadAsStreamAsync();
                    using (var fileStream = new FileStream(localFilePath, FileMode.Create, FileAccess.Write))
                    {
                        await stream.CopyToAsync(fileStream);
                    }
                    return ImageSource.FromFile(localFilePath);
                }
                else
                {
                    Console.WriteLine($"Error: Failed to fetch image. Status Code: {response.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching image: {ex.Message}");
            }

            return null; // Return null if image fetch fails
        }
        #endregion

        #region Insert Asset Audit
        public async Task<ApiResponse> PostAssetAuditData(AssetAuditDetail_IP input)
        {
            string url = GlobalSetting.Instance.BaseEndpoint;
            string path = "PostAssetAuditData";
            ApiResponse result = null;

            var uri = url + path;
            try
            {
                result = await _requestProvider.PostAsync<AssetAuditDetail_IP, ApiResponse>(uri, input, token: GlobalSetting.Instance.Token);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return result;
        }
        #endregion

        //Get Report
        public async Task<ApiResponse> GetAssetAuditList()
        {
            string url = GlobalSetting.Instance.BaseEndpoint;
            string path = "GetAssetAuditList"; // <-- Use the correct endpoint
            ApiResponse result = null;

            var uri = url + path;
            try
            {
                result = await _requestProvider.GetAsync<ApiResponse>(uri, token: GlobalSetting.Instance.Token);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return result;
        }
        public async Task<ApiResponse> GetSupplierAssList(int SupplierId)
        {
            string url = GlobalSetting.Instance.BaseEndpoint;
            string path = $"GetPendingAssetList/{SupplierId}";
            ApiResponse result = null;

            var uri = url + path;
            try
            {
                result = await _requestProvider.GetAsync<ApiResponse>(uri, token: GlobalSetting.Instance.Token);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return result;
        }
        //get Asset List base on Product Code and SupplierId
        public async Task<ApiResponse> GetAssetList(string productCode, int SupplierId)
        {
            string url = GlobalSetting.Instance.BaseEndpoint;
            string path = $"CheckPCAssetNumber/{SupplierId}/{productCode}";
            //string path = $"CheckPCAssetNumber/{productCode}";
            ApiResponse result = null;

            var uri = url + path;
            try
            {
                result = await _requestProvider.GetAsync<ApiResponse>(uri, token: GlobalSetting.Instance.Token);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return result;
        }
        //get Asset List base on Product Code and SupplierId
        public async Task<ApiResponse> GetAssetsBySupplier(int SupplierId)
        {
            string url = GlobalSetting.Instance.BaseEndpoint;
            //string path = $"CheckPCAssetNumber/{SupplierId}/{productCode}";
            string path = $"GetAssetsBySupplier/{SupplierId}";
            ApiResponse result = null;

            var uri = url + path;
            try
            {
                result = await _requestProvider.GetAsync<ApiResponse>(uri, token: GlobalSetting.Instance.Token);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return result;
        }
        public async Task<ApiResponse> GetAuditAsset()
        {
            string url = GlobalSetting.Instance.BaseEndpoint;
            string path = "GetAuditAsset";
            ApiResponse result = null;

            var uri = url + path;
            try
            {
                result = await _requestProvider.GetAsync<ApiResponse>(uri, token: GlobalSetting.Instance.Token);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return result;
        }
        public async Task<string> DownloadAPKAsync(string apkUrl, string fileName)
        {
            var httpClient = new HttpClient();
            var apkData = await httpClient.GetByteArrayAsync(apkUrl);

            var apkPath = Path.Combine(FileSystem.AppDataDirectory, fileName);
            File.WriteAllBytes(apkPath, apkData);

            return apkPath;
        }
        #endregion

        //Upload Image
        public async Task<bool> UploadImageAsync(byte[] imageBytes, string imageName, string Imagepath)
        {
            var client = new HttpClient();
            var content = new MultipartFormDataContent();
            bool result = false;
            string url = GlobalSetting.Instance.BaseEndpoint;
            string path = "UploadImage";

            var uri = url + path;

            var imageContent = new ByteArrayContent(imageBytes);
            imageContent.Headers.ContentType = MediaTypeHeaderValue.Parse("image/jpeg");

            content.Add(imageContent, "file", imageName);
            content.Add(new StringContent(Imagepath), "ImagePath");

            var response = await client.PostAsync(uri, content);

            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine("Image uploaded successfully.");
                result = true;
            }
            else
            {
                Console.WriteLine("Failed to upload image.");
                result = false;
            }
            return result;
        }
        public async Task<ApiResponse<List<Location_OP>>> GetLocationList(int supplierId)
        {
            string url = GlobalSetting.Instance.BaseEndpoint;
            string path = $"GetLocationList/{supplierId}";
            ApiResponse<List<Location_OP>> result = null;

            var uri = url + path;
            try
            {
                result = await _requestProvider.GetAsync<ApiResponse<List<Location_OP>>>(uri, token: GlobalSetting.Instance.Token);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return result;
        }

        #region Purches Team
        public async Task<ApiResponse<List<SupplierDto_OP>>> GetSuppliers()
        {
            string url = GlobalSetting.Instance.BaseEndpoint;
            string path = "GetSupplierDto";
            var uri = url + path;

            try
            {
                // Use generic version
                var result = await _requestProvider.GetAsync<ApiResponse<List<SupplierDto_OP>>>(uri, token: GlobalSetting.Instance.Token);
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetSuppliers Error: {ex.Message}");
                throw; // Re-throw to handle in ViewModel
            }
        }

        public async Task<ApiResponse<List<AssetWithAuditDto>>> GetAssetsWithAuditBySupplierID(int supplierId)
        {
            string url = GlobalSetting.Instance.BaseEndpoint;
            //string path = $"GetAssetsWithAudit?SupplierId={supplierId}";
            string path = $"GetAssetsWithAudit/{supplierId}";
            var uri = url + path;

            try
            {
                var result = await _requestProvider.GetAsync<ApiResponse<List<AssetWithAuditDto>>>(uri, token: GlobalSetting.Instance.Token);
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetAssetBySid Error: {ex.Message}");
                throw;
            }
        }

        public async Task<ApiResponse> PostApprovalByPurchase(ApprovalByAuditIdBulk_IP request)
        {
            string url = GlobalSetting.Instance.BaseEndpoint;
            string path = "PostApprovalByPurchase";
            ApiResponse result = null;
            var uri = url + path;
            try
            {
                result = await _requestProvider.PostAsync<ApprovalByAuditIdBulk_IP, ApiResponse>(uri, request, token: GlobalSetting.Instance.Token);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetAssetBySid Error: {ex.Message}");
                throw;
            }
            return result;
        }
        public async Task<ApiResponse> PostRejectByPurchase(ApprovalByAuditIdBulk_IP request)
        {
            string url = GlobalSetting.Instance.BaseEndpoint;
            string path = "PostRejectByPurchase";
            ApiResponse result = null;
            var uri = url + path;
            try
            {
                result = await _requestProvider.PostAsync<ApprovalByAuditIdBulk_IP, ApiResponse>(uri, request, token: GlobalSetting.Instance.Token);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetAssetBySid Error: {ex.Message}");
                throw;
            }
            return result;
        }

        #endregion

        #region MyRegion
        public async Task<ApiResponse<List<AssetWithAuditDto>>> GetAssetsWithFinanceAuditBySupplierID(int supplierId)
        {
            string url = GlobalSetting.Instance.BaseEndpoint;
            string path = $"GetAssetsWithFinanceAudit/{supplierId}";
            var uri = url + path;
            try
            {
                var result = await _requestProvider.GetAsync<ApiResponse<List<AssetWithAuditDto>>>(uri, token: GlobalSetting.Instance.Token);
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetAssetsWithFinanceAuditBySupplierID Error: {ex.Message}");
                throw;
            }
        }
        public async Task<ApiResponse> PostApprovalByFinace(ApprovalByAuditIdFBulk_IP request)
        {
            string url = GlobalSetting.Instance.BaseEndpoint;
            string path = "PostApprovalByFinace";
            ApiResponse result = null;
            var uri = url + path;
            try
            {
                result = await _requestProvider.PostAsync<ApprovalByAuditIdFBulk_IP, ApiResponse>(uri, request, token: GlobalSetting.Instance.Token);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetAssetBySid Error: {ex.Message}");
                throw;
            }
            return result;
        }
        // Post Reject By Finace
        public async Task<ApiResponse> PostRejectByFinace(ApprovalByAuditIdFBulk_IP request)
        {
            string url = GlobalSetting.Instance.BaseEndpoint;
            string path = "PostRejectByFinace";
            ApiResponse result = null;
            var uri = url + path;
            try
            {
                result = await _requestProvider.PostAsync<ApprovalByAuditIdFBulk_IP, ApiResponse>(uri, request, token: GlobalSetting.Instance.Token);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetAssetBySid Error: {ex.Message}");
                throw;
            }
            return result;
        }
        #endregion
    }
}
