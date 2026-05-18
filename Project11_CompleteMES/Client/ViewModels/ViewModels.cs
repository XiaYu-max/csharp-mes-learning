using Project11.Client.Models;
using Project11.Client.Services;
using System.Collections.ObjectModel;
using System.Windows;

namespace Project11.Client.ViewModels;

// ── 主 ViewModel：協調各子 ViewModel ──────────────────
public class MainViewModel : BaseViewModel
{
    private readonly DashboardApiService _dashSvc;

    public ProductViewModel   Products   { get; }
    public WorkOrderViewModel WorkOrders { get; }

    // Dashboard 資料
    private DashboardDto? _dashboard;
    public  DashboardDto? Dashboard { get => _dashboard; set => SetProperty(ref _dashboard, value); }

    private string _status = "就緒";
    public  string Status  { get => _status; set => SetProperty(ref _status, value); }

    private int _selectedTabIndex;
    public  int SelectedTabIndex { get => _selectedTabIndex; set => SetProperty(ref _selectedTabIndex, value); }

    public AsyncRelayCommand LoadDashboardCommand { get; }

    public MainViewModel(DashboardApiService dashSvc, ProductApiService productSvc, WorkOrderApiService workOrderSvc)
    {
        _dashSvc   = dashSvc;
        Products   = new ProductViewModel(productSvc);
        WorkOrders = new WorkOrderViewModel(workOrderSvc, productSvc);

        LoadDashboardCommand = new AsyncRelayCommand(LoadDashboardAsync);
        _ = LoadDashboardAsync();
    }

    private async Task LoadDashboardAsync()
    {
        try
        {
            Dashboard = await _dashSvc.GetAsync();
            Status    = "儀表板已更新";
        }
        catch (Exception ex)
        {
            Status = $"❌ 無法連線 API：{ex.Message}";
        }
    }
}

// ── 產品 ViewModel ────────────────────────────────────
public class ProductViewModel : BaseViewModel
{
    private readonly ProductApiService _svc;
    public ObservableCollection<ProductDto> Items   { get; } = new();
    private ProductDto? _selected;
    public  ProductDto? Selected { get => _selected; set { SetProperty(ref _selected, value); CommandManager.InvalidateRequerySuggested(); } }
    private string _status = "";
    public  string Status  { get => _status; set => SetProperty(ref _status, value); }

    public AsyncRelayCommand LoadCommand;
    public AsyncRelayCommand DeleteCommand;

    public ProductViewModel(ProductApiService svc)
    {
        _svc          = svc;
        LoadCommand   = new AsyncRelayCommand(LoadAsync);
        DeleteCommand = new AsyncRelayCommand(DeleteAsync, () => Selected != null);
        _ = LoadAsync();
    }

    public async Task LoadAsync()
    {
        try
        {
            var list = await _svc.GetAllAsync();
            Items.Clear();
            if (list != null) foreach (var p in list) Items.Add(p);
            Status = $"已載入 {Items.Count} 項產品";
        }
        catch (Exception ex) { Status = $"❌ {ex.Message}"; }
    }

    private async Task DeleteAsync()
    {
        if (Selected is null) return;
        if (MessageBox.Show($"確定刪除「{Selected.Name}」？", "確認", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;
        if (await _svc.DeleteAsync(Selected.Id))
        {
            Items.Remove(Selected);
            Status = "✅ 已刪除";
        }
    }
}

// ── 工單 ViewModel ────────────────────────────────────
public class WorkOrderViewModel : BaseViewModel
{
    private readonly WorkOrderApiService _woSvc;
    private readonly ProductApiService   _prodSvc;

    public ObservableCollection<WorkOrderDto> Items     { get; } = new();
    public ObservableCollection<ProductDto>   Products  { get; } = new();

    private WorkOrderDto? _selected;
    public  WorkOrderDto? Selected { get => _selected; set { SetProperty(ref _selected, value); CommandManager.InvalidateRequerySuggested(); } }

    private string _status = "";
    public  string Status  { get => _status; set => SetProperty(ref _status, value); }

    public AsyncRelayCommand LoadCommand;
    public AsyncRelayCommand StartCommand;
    public AsyncRelayCommand CompleteCommand;

    public WorkOrderViewModel(WorkOrderApiService woSvc, ProductApiService prodSvc)
    {
        _woSvc   = woSvc;
        _prodSvc = prodSvc;
        LoadCommand     = new AsyncRelayCommand(LoadAsync);
        StartCommand    = new AsyncRelayCommand(StartAsync,    () => Selected?.Status == "Pending");
        CompleteCommand = new AsyncRelayCommand(CompleteAsync, () => Selected?.Status == "InProgress");
        _ = LoadAsync();
    }

    public async Task LoadAsync()
    {
        try
        {
            var list = await _woSvc.GetAllAsync();
            Items.Clear();
            if (list != null) foreach (var w in list) Items.Add(w);

            var prods = await _prodSvc.GetAllAsync();
            Products.Clear();
            if (prods != null) foreach (var p in prods) Products.Add(p);

            Status = $"已載入 {Items.Count} 筆工單";
        }
        catch (Exception ex) { Status = $"❌ {ex.Message}"; }
    }

    private async Task StartAsync()
    {
        if (Selected is null) return;
        var result = await _woSvc.StartAsync(Selected.Id);
        if (result != null)
        {
            var i = Items.IndexOf(Selected);
            Items[i] = result;
            Status = $"✅ 工單 {result.OrderNumber} 已開始";
        }
    }

    private async Task CompleteAsync()
    {
        if (Selected is null) return;
        var result = await _woSvc.CompleteAsync(Selected.Id);
        if (result != null)
        {
            var i = Items.IndexOf(Selected);
            Items[i] = result;
            Status = $"✅ 工單 {result.OrderNumber} 已完工";
        }
    }
}
