using SupplierATSApp.Models;

using static SupplierATSApp.Services.ApiServices;
using static SupplierATSApp.ViewModels.ApprovalPurchaseAsstListLastViewModel;

namespace SupplierATSApp.Services.Interface
{
    public interface IApiService
    {
        Task<ApiResponse> LoginWithOtp(LoginEmailRequest request);
        Task<ApiResponse> VerifyOtp(LoginRequest request);
        Task<ApiResponse> PostResetPassword(ResetPasswordModel_IP request);
        Task<ApiResponse> GetProfileData(int UserId);
        Task<ApiResponse> PostUserProfile(UpdateProfileModel_OP request);
        Task<ApiResponse> GetUserProfile(int UserId);
        Task<ApiResponse<List<ProductCode_OP>>> GetProductList();
        Task<ApiResponse> PostRegisterAsset(SupplierAssetModel_IP request);
        Task<ApiResponse> RegisterAssetByFinace(SupplierAssetModel_IP request);
        Task<ProductAssetResponse> GetProductAssList(int SupplierId);
        Task<ProductAssetResponse> GetProductAssListForFinace(int SupplierId);
        Task<ApiResponse> GetAssetList(string productCode, int SupplierId);
        Task<AssetDetails_OP> GetAssetDetails(string assetNumber);
        Task<ApiResponse> PostBulkAssetAuditData(List<AssetAuditDetail_IP> input);
        Task<bool> UploadImageAsync(byte[] imageBytes, string imageName, string ImagePath);
        Task<ImageSource> GetImageFromServer(string imageName, string ImagePath);
        Task<ApiResponse> PostAssetAuditData(AssetAuditDetail_IP input);
        Task<ApiResponse> GetAuditAsset();
        Task<ApiResponse<List<Location_OP>>> GetLocationList(int supplierId);
        Task<ApiResponse> GetAssetAuditList();
        Task<ApiResponse> GetSupplierAssList(int SupplierId);
        Task<string> DownloadAPKAsync(string apkUrl, string fileName);
        Task<ApiResponse> GetAssetsBySupplier(int SupplierId);

        #region Purches Team
        Task<ApiResponse<List<SupplierDto_OP>>> GetSuppliers();
        Task<ApiResponse<List<AssetWithAuditDto>>> GetAssetsWithAuditBySupplierID(int supplierId);
        Task<ApiResponse> PostApprovalByPurchase(ApprovalByAuditIdBulk_IP request);
        Task<ApiResponse> PostRejectByPurchase(ApprovalByAuditIdBulk_IP request);
        #endregion

        #region MyRegion
        Task<ApiResponse<List<AssetWithAuditDto>>> GetAssetsWithFinanceAuditBySupplierID(int supplierId);
        Task<ApiResponse> PostApprovalByFinace(ApprovalByAuditIdFBulk_IP request);
        Task<ApiResponse> PostRejectByFinace(ApprovalByAuditIdFBulk_IP request);
        #endregion
    }
}

