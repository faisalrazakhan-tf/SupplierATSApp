using Acr.UserDialogs;
using AndroidX.Browser.Trusted;
using CPMCD.Dotvanta.ApiCaller;
using Microsoft.Maui.Controls;
using Newtonsoft.Json;
using Prism.Navigation;
using SupplierATSApp.Models;

using SupplierATSApp.Services;
using SupplierATSApp.Services.Interface;
using SupplierATSApp.ViewModels.Base;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SupplierATSApp.ViewModels
{
    public class ReportPageViewModel : ViewModelBase
    {
        private readonly IApiService apiService;
        private readonly IUserDialogs _ud;
        private readonly ApiCallerService _apiCaller;

        public ObservableCollection<AssetAudit> ReportDataListCompleted { get; set; }
        public ObservableCollection<Asset> ReportDataListPending { get; set; }

        public DelegateCommand SubmitButtonCommand { get; }
        public DelegateCommand BackButtonCommand { get; }
        public DelegateCommand<AssetAudit> ToggleCardCommand { get; set; }

        public List<string> TimePeriodList { get; set; }
        public List<string> StatusList { get; set; }

        public string TimePeriod { get; set; }
        public string Status { get; set; }
        public string TotalAudits { get; set; }

        public bool PendingList { get; set; }
        public bool CompletedList { get; set; }

        private string _loadingText;
        public string LoadingText
        {
            get => _loadingText;
            set => SetProperty(ref _loadingText, value);
        }

        public ReportPageViewModel(INavigationService navigationService, IUserDialogs userDialogs, ApiCallerService apiCaller): base(navigationService)
        {
            _ud = userDialogs;
            apiService = new ApiServices();
            _apiCaller = apiCaller;

            SubmitButtonCommand = new DelegateCommand(async () => await SubmitAsync());
            BackButtonCommand = new DelegateCommand(async () => await BackAsync());
            ToggleCardCommand = new DelegateCommand<AssetAudit>(ToggleCardHandler);

            InitLists();
        }

        private void ToggleCardHandler(AssetAudit auditItem)
        {
            if (auditItem == null)
                return;
            auditItem.IsExpanded = !auditItem.IsExpanded;
            RaisePropertyChanged(nameof(ReportDataListCompleted));
        }

        private void InitLists()
        {
            TimePeriodList = new List<string> { "Current Period", "Previous Period" };
            StatusList = new List<string> { "Completed", "Pending" };
        }

        private async Task BackAsync()
        {
            await _navigationService.GoBackAsync();
        }

        // ============================================
        // MAIN SUBMIT HANDLER (FAST)
        // ============================================
        int userId = GlobalSetting.Instance.User.UserId;
        int currentMonth = DateTime.Now.Month;
        private async Task SubmitAsync()
        {
            if (string.IsNullOrEmpty(Status) || string.IsNullOrEmpty(TimePeriod))
                return;

            try
            {
                _ud.ShowLoading("Loading...");
                
                int targetMonth = TimePeriod == "Current Period" ? currentMonth : currentMonth - 1;
                var response = await _apiCaller.GetAsync<ApiResponse>(endpoint:"GetAssetAuditList", token:GlobalSetting.Instance.Token);
                if (response == null)
                    return;
                var wrapper = JsonConvert.DeserializeObject<AssetAuditResponse>(response.Data.Data.ToString());
                if (wrapper == null)
                    return;
                var audits = wrapper.Audits?.Where(x => x.AuditedBy == userId && x.AuditedDate.Month == targetMonth).ToList() ?? new List<AssetAudit>();
                var assets = wrapper.Assets ?? new List<Asset>();
                if (Status == "Completed")
                    await LoadCompletedAsync(audits, assets);
                else
                    await LoadPendingAsync(audits, assets);

                RaisePropertyChanged(nameof(PendingList));
                RaisePropertyChanged(nameof(CompletedList));
            }
            catch (Exception ex)
            {
                _ud.Alert(ex.Message, "Error", "OK");
            }
            finally
            {
                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    await Task.Delay(300); // allow CollectionView/ListView to render
                    _ud.HideLoading();
                });
            }
        }

        // ============================================
        // LOAD COMPLETED WITH PARALLEL ASSET DETAILS
        // ============================================
        private async Task LoadCompletedAsync(List<AssetAudit> audits, List<Asset> assets)
        {
            CompletedList = true;
            PendingList = false;

            if (audits.Count == 0)
            {
                ReportDataListCompleted = new();
                TotalAudits = "0";

                RaisePropertyChanged(nameof(ReportDataListCompleted));
                RaisePropertyChanged(nameof(TotalAudits));
                return;
            }

            var groups = audits.GroupBy(a => a.AssetID).ToList();
            var detailCache = new Dictionary<string, AssetDetails_OP>();
            using var throttler = new SemaphoreSlim(5);
            int total = groups.Count;
            int loaded = 0;
            var tasks = groups.Select(async group =>
            {
                await throttler.WaitAsync();

                try
                {
                    var first = group.First();
                    var assetNo = assets.FirstOrDefault(a => a.AssetId == group.Key)?.AssetNumber ?? "-";

                    AssetDetails_OP details = null;

                    if (!string.IsNullOrEmpty(assetNo))
                    {
                        if (!detailCache.ContainsKey(assetNo))
                        {
                            var response = await _apiCaller.GetAsync<AssetDetails_OP>(
                                $"GetAssetDetails/{assetNo}",
                                GlobalSetting.Instance.Token);

                            detailCache[assetNo] = response?.Data;
                        }

                        details = detailCache[assetNo];
                    }

                    int currentLoaded = Interlocked.Increment(ref loaded);

                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        _ud.ShowLoading($"Loading {currentLoaded}/{total}...");
                    });

                    return new AssetAudit
                    {
                        AssetID = group.Key,
                        AssetNo = assetNo,
                        Asset_Exist = first.Asset_Exist ?? "-",
                        Asset_in_Use = first.Asset_in_Use ?? "-",
                        Asset_plate_Avaiable = first.Asset_plate_Avaiable ?? "-",
                        Asset_plate_Attached = first.Asset_plate_Attached ?? "-",
                        CapturedImage = first.CapturedImage ?? "-",
                        SupplierRemark = first.SupplierRemark ?? "-",
                        Remark = first.Remark ?? "-",
                        ProgressStatus = first.ProgressStatus ?? "-",
                        AuditedDate = first.AuditedDate,

                        ProductCode = details?.ProductCode ?? "-",
                        PartNumber = details?.PartNumber ?? "-",
                        ServicePartNumber = details?.ServicePartNumbers ?? "-",
                        Description = details?.Description ?? "-"
                    };
                }
                finally
                {
                    throttler.Release();
                }
            });

            var completedList = (await Task.WhenAll(tasks)).ToList();

            MainThread.BeginInvokeOnMainThread(() =>
            {
                ReportDataListCompleted = new ObservableCollection<AssetAudit>(completedList);

                TotalAudits = completedList.Count.ToString();

                RaisePropertyChanged(nameof(ReportDataListCompleted));
                RaisePropertyChanged(nameof(TotalAudits));
            });

            // Give UI time to bind/render
            await Task.Delay(200);
        }
        // ============================================
        // LOAD PENDING LIST
        // ============================================

        private async Task LoadPendingAsync(List<AssetAudit> audits, List<Asset> assets)
        {
            PendingList = true;
            CompletedList = false;

            var completedIds = audits.Select(a => a.AssetID).ToHashSet();
            var pendingAssets = assets.Where(a => !completedIds.Contains(a.AssetId)).ToList();

            if (pendingAssets.Count == 0)
            {
                ReportDataListPending = new();
                TotalAudits = "0";

                RaisePropertyChanged(nameof(ReportDataListPending));
                RaisePropertyChanged(nameof(TotalAudits));
                return;
            }

            int total = pendingAssets.Count;
            int loaded = 0;
            var result = new List<Asset>();

            foreach (var asset in pendingAssets)
            {
                result.Add(asset);

                loaded++;

                if (loaded % 10 == 0 || loaded == total)
                {
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        _ud.ShowLoading($"Loading Pending {loaded}/{total} ({(loaded * 100.0 / total):F0}%)");
                    });

                    await Task.Yield();
                }
            }

            MainThread.BeginInvokeOnMainThread(() =>
            {
                ReportDataListPending = new ObservableCollection<Asset>(result);

                TotalAudits = result.Count.ToString();

                RaisePropertyChanged(nameof(ReportDataListPending));
                RaisePropertyChanged(nameof(TotalAudits));
            });

            // wait for UI binding/rendering
            await Task.Delay(200);
        }
    }
}
