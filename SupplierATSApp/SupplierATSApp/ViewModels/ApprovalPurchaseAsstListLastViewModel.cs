using Acr.UserDialogs;
using CPMCD.Dotvanta.ApiCaller;
using SupplierATSApp.Models;

using SupplierATSApp.Services.Interface;
using SupplierATSApp.ViewModels.Base;
using System.Collections.ObjectModel;
using static SupplierATSApp.Services.ApiServices;

namespace SupplierATSApp.ViewModels
{
    public class ApprovalPurchaseAsstListLastViewModel : ViewModelBase
    {
        private readonly IApiService _apiService;
        private readonly IUserDialogs _userDialogs;
        public ObservableCollection<AssetWithAuditDto> ReportDataListCompleted { get; } = new ObservableCollection<AssetWithAuditDto>();
        private List<AssetWithAuditDto> _masterAssetList = new();

        private bool _isSummaryExpanded = false;
        public bool IsSummaryExpanded
        {
            get => _isSummaryExpanded;
            set => SetProperty(ref _isSummaryExpanded, value);
        }

        private string _summaryToggleIcon = "ic_up.png";
        public string SummaryToggleIcon
        {
            get => _summaryToggleIcon;
            set => SetProperty(ref _summaryToggleIcon, value);
        }

        public DelegateCommand ToggleSummaryCommand { get; set; }

        public DelegateCommand BackButtonCommand { get; }
        public DelegateCommand<AssetWithAuditDto> ToggleCommand { get; }
        public DelegateCommand ApprovalByPurchase { get; }
        public DelegateCommand RejectByPurchase { get; }
        public DelegateCommand FilterLegend { get; }

        private bool _isVisibleForPurches;
        public bool isVisibleForPurches
        {
            get => _isVisibleForPurches;
            set => SetProperty(ref _isVisibleForPurches, value);
        }
        private bool _isVisibleForFinace;
        public bool isVisibleForFinace
        {
            get => _isVisibleForFinace;
            set => SetProperty(ref _isVisibleForFinace, value);
        }

        private readonly ApiCallerService _apiCaller;

        public ApprovalPurchaseAsstListLastViewModel(INavigationService navigationService,IApiService apiService, ApiCallerService apiCallerService, IUserDialogs userDialogs): base(navigationService)
        {
            _apiService = apiService;
            _userDialogs = userDialogs;
            _apiCaller = apiCallerService;

            ToggleSummaryCommand = new DelegateCommand(SummaryToggle);

            if (GlobalSetting.Instance.User.RoleId == 1)
            {
                isVisibleForFinace = true;
                isVisibleForPurches = false;
                RaisePropertyChanged(nameof(isVisibleForFinace));
                RaisePropertyChanged(nameof(isVisibleForPurches));
            }
            else
            {
                isVisibleForFinace = false;
                isVisibleForPurches = true;
                RaisePropertyChanged(nameof(isVisibleForFinace));
                RaisePropertyChanged(nameof(isVisibleForPurches));
            }

            BackButtonCommand = new DelegateCommand(async () => await _navigationService.GoBackAsync());
            ToggleCommand = new DelegateCommand<AssetWithAuditDto>(Toggle);
            ApprovalByPurchase = new DelegateCommand(OnApprove);
            RejectByPurchase = new DelegateCommand(OnReject);
            FilterLegend = new DelegateCommand(OnFilterLegend);
        }

        #region COUNTS
        private int _totalAssets;
        public int TotalAssets { get => _totalAssets; set => SetProperty(ref _totalAssets, value); }

        private int _totalPendingAudit;
        public int TotalPendingAudit { get => _totalPendingAudit; set => SetProperty(ref _totalPendingAudit, value); }

        private int _totalVerifyAsset;
        public int TotalVerifyAsset { get => _totalVerifyAsset; set => SetProperty(ref _totalVerifyAsset, value); }
        #endregion

        public SupplierDto_OP model { get; set; }

        #region LOAD DATA
        public override async void OnNavigatedTo(INavigationParameters parameters)
        {
            if (parameters.TryGetValue("SupplierData", out SupplierDto_OP supplier))
            {
                model = supplier;   
                await LoadDataAsync(supplier.SupplierId);
            }
        }

        private async Task LoadDataAsync(int supplierId)
        {
            _userDialogs.ShowLoading("Loading...");

            try
            {
                ApiResponse<List<AssetWithAuditDto>> response;

                if (GlobalSetting.Instance.User.RoleId == 1)
                {
                    var result = await _apiCaller.GetAsync<ApiResponse<List<AssetWithAuditDto>>>($"GetAssetsWithFinanceAudit/{supplierId}",token: GlobalSetting.Instance.Token);
                    response = result.Data;
                }
                else
                {
                    var result = await _apiCaller.GetAsync<ApiResponse<List<AssetWithAuditDto>>>($"GetAssetsWithAudit/{supplierId}", token: GlobalSetting.Instance.Token);
                    response = result.Data;
                }

                var list = response?.Data ?? new List<AssetWithAuditDto>();
                if (GlobalSetting.Instance.User.RoleId == 1) // Finance
                {
                    _masterAssetList = list.Where(x => x.FinanceVerificationStatus != null || x.FinanceVerificationStatus != 0).ToList();
                }
                else
                {
                    _masterAssetList = list;
                }

                ApplyCounts();
                ApplyFilter();
            }
            catch (Exception ex)
            {
                await App.Current.MainPage.DisplayAlert("Error", ex.Message,"OK");
            }
            finally
            {
                _userDialogs.HideLoading();
            }
        }
        private void ApplyCounts()
        {
            TotalAssets = _masterAssetList.Count;

            TotalPendingAudit = _masterAssetList.Count(x =>
                x.PUDVerificationStatus == 3 ||
                (x.PUDVerificationStatus == 1 && x.FinanceVerificationStatus == 3));

            TotalVerifyAsset = _masterAssetList.Count(x =>
                x.PUDVerificationStatus == 1 || x.PUDVerificationStatus == 2);

            RaisePropertyChanged(nameof(TotalAssets));
            RaisePropertyChanged(nameof(TotalPendingAudit));
            RaisePropertyChanged(nameof(TotalVerifyAsset));
        }
        #endregion

        #region TOGGLE
        private void Toggle(AssetWithAuditDto item)
        {
            item.IsExpanded = !item.IsExpanded;
            item.ToggleIcon = item.IsExpanded ? "ic_up.png" : "ic_down.png";
        }
        private void SummaryToggle()
        {
            IsSummaryExpanded = !IsSummaryExpanded;
            SummaryToggleIcon = IsSummaryExpanded ? "ic_up.png" : "ic_down.png";
            RaisePropertyChanged(nameof(IsSummaryExpanded));
            RaisePropertyChanged(nameof(SummaryToggleIcon));
        }
        #endregion

        #region APPROVAL / REJECT Purches
        public string AuditRemark { get; set; }
        private List<AssetWithAuditDto> SelectedAssets => ReportDataListCompleted.Where(x => x.IsSelected).ToList();
     
        private async void OnApprove()
        {
            if (!SelectedAssets.Any())
            {
                await _userDialogs.AlertAsync("Select at least one asset", "Validation", "OK");
                return;
            }

            var roleids = GlobalSetting.Instance.User.RoleId;
            if(roleids == 1)
            {
                var request = new ApprovalByAuditIdFBulk_IP
                {
                    Approvals = SelectedAssets.Select(x => new ApprovalByAuditIdF_IP
                    {
                        AuditID = x.AuditID,
                        FinanceVerificationStatus = 1,
                        FinanceVerificationDoneBy = GlobalSetting.Instance.User.UserId,
                        FinanceRemarks = AuditRemark
                    }).ToList()
                };
                await _apiCaller.PostAsync<ApprovalByAuditIdFBulk_IP, ApiResponse>("PostApprovalByFinace", request, token: GlobalSetting.Instance.Token);
                //await _apiService.PostApprovalByFinace(request);
                await LoadDataAsync(model.SupplierId);
            }
            else
            {
                var request = new ApprovalByAuditIdBulk_IP
                {
                    Approvals = SelectedAssets.Select(x => new ApprovalByAuditId_IP
                    {
                        AuditID = x.AuditID,
                        PUDVerificationStatus = 1,
                        FinanceVerificationStatus = 3,
                        PUDVerificationDoneBy = GlobalSetting.Instance.User.UserId,
                        PUDRemarks = AuditRemark
                    }).ToList()
                };
                await _apiCaller.PostAsync<ApprovalByAuditIdBulk_IP, ApiResponse>("PostApprovalByPurchase", request, token: GlobalSetting.Instance.Token);
                await LoadDataAsync(model.SupplierId);
            }
        }

        private async void OnReject()
        {
            if (!SelectedAssets.Any())
            {
                await _userDialogs.AlertAsync("Select at least one asset", "Validation", "OK");
                return;
            }

            var roleids = GlobalSetting.Instance.User.RoleId;
            if (roleids == 1)
            {
                var request = new ApprovalByAuditIdFBulk_IP
                {
                    Approvals = SelectedAssets.Select(x => new ApprovalByAuditIdF_IP
                    {
                        AuditID = x.AuditID,
                        FinanceVerificationStatus = 2,
                        FinanceVerificationDoneBy = GlobalSetting.Instance.User.UserId,
                        FinanceRemarks = AuditRemark
                    }).ToList()
                };
                await _apiCaller.PostAsync<ApprovalByAuditIdFBulk_IP, ApiResponse>("PostRejectByFinace", request, token: GlobalSetting.Instance.Token);
                await LoadDataAsync(model.SupplierId);

            }
            else
            {
                var request = new ApprovalByAuditIdBulk_IP
                {
                    Approvals = SelectedAssets.Select(x => new ApprovalByAuditId_IP
                    {
                        AuditID = x.AuditID,
                        PUDVerificationStatus = 2,
                        PUDVerificationDoneBy = GlobalSetting.Instance.User.UserId,
                        PUDRemarks = AuditRemark
                    }).ToList()
                };
                await _apiCaller.PostAsync<ApprovalByAuditIdBulk_IP, ApiResponse>("PostRejectByPurchase", request, token: GlobalSetting.Instance.Token);
                await LoadDataAsync(model.SupplierId);
            }
        }
        #endregion


        #region FILTER
        public enum AuditFilterType
        {
            All,
            PendingPurchase,
            ConfirmedPurchase,
            RejectedPurchase,
            ConfirmedFinance,
            RejectedFinance
        }

        private AuditFilterType _currentFilter = AuditFilterType.All;
        public AuditFilterType CurrentFilter
        {
            get => _currentFilter;
            set { SetProperty(ref _currentFilter, value); ApplyFilter(); }
        }

        private void ApplyFilter()
        {
            ReportDataListCompleted.Clear();

            IEnumerable<AssetWithAuditDto> data = CurrentFilter switch
            {
                AuditFilterType.PendingPurchase => _masterAssetList.Where(x => x.PUDVerificationStatus == 3),
                AuditFilterType.ConfirmedPurchase => _masterAssetList.Where(x => x.PUDVerificationStatus == 1 && x.FinanceVerificationStatus == 3),
                AuditFilterType.RejectedPurchase => _masterAssetList.Where(x => x.PUDVerificationStatus == 2),
                AuditFilterType.ConfirmedFinance => _masterAssetList.Where(x => x.FinanceVerificationStatus == 1),
                AuditFilterType.RejectedFinance => _masterAssetList.Where(x => x.FinanceVerificationStatus == 2),
                _ => _masterAssetList
            };

            foreach (var item in data)
            {
                item.IsExpanded = false;
                item.ToggleIcon = "ic_down.png";
                ReportDataListCompleted.Add(item);
            }
        }

        private async void OnFilterLegend()
        {
            var result = await _userDialogs.ActionSheetAsync(
                title: "Filter by Status",
                cancel: "Cancel",
                destructive: null,
                buttons: new[]
                {
                    "Pending with TKM Purchase",
                    "Confirmed by TKM Purchase",
                    "Rejected by TKM Purchase",
                    "Confirmed by TKM Finance",
                    "Rejected by TKM Finance"
                });

            CurrentFilter = result switch
            {
                "Pending with TKM Purchase" => AuditFilterType.PendingPurchase,
                "Confirmed by TKM Purchase" => AuditFilterType.ConfirmedPurchase,
                "Rejected by TKM Purchase" => AuditFilterType.RejectedPurchase,
                "Confirmed by TKM Finance" => AuditFilterType.ConfirmedFinance,
                "Rejected by TKM Finance" => AuditFilterType.RejectedFinance,
                _ => AuditFilterType.All
            };
        }
        #endregion
    }
}
