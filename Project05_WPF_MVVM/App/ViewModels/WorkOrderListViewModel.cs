using Project05.Models;
using System.Collections.ObjectModel;
using System.Windows;

namespace Project05.ViewModels;

/// <summary>
/// 工單清單頁面的 ViewModel
///
/// MVVM 分工：
///   Model      = WorkOrder.cs（純資料，無 UI 邏輯）
///   ViewModel  = 這個檔案（UI 邏輯、命令、狀態，不參照任何 XAML 元件）
///   View       = WorkOrderListView.xaml（只管排版，不寫邏輯）
///
/// Odoo 對比：
///   ViewModel ≈ Odoo wizard 的 onchange / compute，負責動態計算 UI 狀態。
/// </summary>
public class WorkOrderListViewModel : BaseViewModel
{
    // ── 私有欄位 ──────────────────────────────────────
    private string _searchText  = string.Empty;
    private string _statusFilter = "所有狀態";
    private WorkOrder? _selectedOrder;
    private bool   _isLoading;

    // ── 公開屬性（每個都呼叫 SetProperty 讓 UI 自動更新）──
    public string SearchText
    {
        get => _searchText;
        set
        {
            SetProperty(ref _searchText, value);
            ApplyFilter();  // 即時過濾
        }
    }

    public string StatusFilter
    {
        get => _statusFilter;
        set
        {
            SetProperty(ref _statusFilter, value);
            ApplyFilter();
        }
    }

    public WorkOrder? SelectedOrder
    {
        get => _selectedOrder;
        set => SetProperty(ref _selectedOrder, value);
    }

    public bool IsLoading
    {
        get => _isLoading;
        set => SetProperty(ref _isLoading, value);
    }

    // 統計數字（computed properties，相當於 Odoo @api.depends）
    public int TotalCount     => AllOrders.Count;
    public int PendingCount   => AllOrders.Count(o => o.Status == WorkOrderStatus.Pending);
    public int InProgressCount=> AllOrders.Count(o => o.Status == WorkOrderStatus.InProgress);
    public int CompletedCount => AllOrders.Count(o => o.Status == WorkOrderStatus.Completed);

    // ── ObservableCollection：List 的進化版，改動時自動通知 DataGrid ──
    // Python 對比：相當於 Vue.js 的 reactive list，任何 Add/Remove 都會立刻更新 UI
    public ObservableCollection<WorkOrder> AllOrders     { get; } = new();
    public ObservableCollection<WorkOrder> FilteredOrders{ get; } = new();
    public List<string> StatusOptions { get; } = new() { "所有狀態", "⏳ 待執行", "🔄 進行中", "✅ 已完工", "❌ 已取消" };

    // ── 命令（ICommand）：替代 Code-Behind 的 Button_Click ──
    public RelayCommand AddOrderCommand    { get; }
    public RelayCommand DeleteOrderCommand { get; }
    public RelayCommand CompleteCommand    { get; }
    public RelayCommand RefreshCommand     { get; }

    public WorkOrderListViewModel()
    {
        // 建立命令，傳入 lambda（相當於 Python def + 函式物件）
        AddOrderCommand    = new RelayCommand(AddOrder);
        DeleteOrderCommand = new RelayCommand(DeleteOrder, () => SelectedOrder is not null);
        CompleteCommand    = new RelayCommand(CompleteOrder,
            () => SelectedOrder?.Status == WorkOrderStatus.InProgress);
        RefreshCommand     = new RelayCommand(LoadData);

        LoadData();
    }

    // ── 資料載入 ─────────────────────────────────────
    private void LoadData()
    {
        IsLoading = true;
        AllOrders.Clear();

        var data = new List<WorkOrder>
        {
            new() { Id=1, OrderNumber="WO-2024-001", ProductName="PCB 主板 A型",    PlannedQty=100, CompletedQty=100, Status=WorkOrderStatus.Completed,  AssignedMachine="SMT-01", CreatedAt=DateTime.Now.AddDays(-10) },
            new() { Id=2, OrderNumber="WO-2024-002", ProductName="散熱風扇 60mm",   PlannedQty=200, CompletedQty=150, Status=WorkOrderStatus.InProgress, AssignedMachine="CNC-01", CreatedAt=DateTime.Now.AddDays(-3)  },
            new() { Id=3, OrderNumber="WO-2024-003", ProductName="電源供應器 500W", PlannedQty=50,  CompletedQty=0,   Status=WorkOrderStatus.Pending,    AssignedMachine="PACK-01",CreatedAt=DateTime.Now.AddDays(-1)  },
            new() { Id=4, OrderNumber="WO-2024-004", ProductName="記憶體模組 8GB",  PlannedQty=150, CompletedQty=150, Status=WorkOrderStatus.Completed,  AssignedMachine="SMT-02", CreatedAt=DateTime.Now.AddDays(-15) },
            new() { Id=5, OrderNumber="WO-2024-005", ProductName="PCB 主板 B型",    PlannedQty=80,  CompletedQty=20,  Status=WorkOrderStatus.InProgress, AssignedMachine="SMT-01", CreatedAt=DateTime.Now.AddDays(-2)  },
            new() { Id=6, OrderNumber="WO-2024-006", ProductName="固態硬碟 256GB",  PlannedQty=60,  CompletedQty=0,   Status=WorkOrderStatus.Pending,    AssignedMachine="PACK-02",CreatedAt=DateTime.Now             },
        };

        foreach (var item in data) AllOrders.Add(item);

        IsLoading = false;
        ApplyFilter();
        NotifyCounters();
    }

    // ── 過濾邏輯 ─────────────────────────────────────
    private void ApplyFilter()
    {
        FilteredOrders.Clear();

        var keyword = SearchText.Trim().ToLower();
        var results = AllOrders.Where(o =>
            (string.IsNullOrEmpty(keyword) ||
             o.OrderNumber.ToLower().Contains(keyword) ||
             o.ProductName.ToLower().Contains(keyword)) &&
            (StatusFilter == "所有狀態" || o.StatusText == StatusFilter)
        );

        foreach (var item in results) FilteredOrders.Add(item);
    }

    // ── 命令實作 ─────────────────────────────────────
    private void AddOrder()
    {
        var orderNo = $"WO-{DateTime.Now:yyyy}-{AllOrders.Count + 1:D3}";
        var newOrder = new WorkOrder
        {
            Id            = AllOrders.Count + 1,
            OrderNumber   = orderNo,
            ProductName   = "新產品（請修改）",
            PlannedQty    = 100,
            CompletedQty  = 0,
            Status        = WorkOrderStatus.Pending,
            AssignedMachine = "CNC-01",
            CreatedAt     = DateTime.Now
        };
        AllOrders.Add(newOrder);
        ApplyFilter();
        NotifyCounters();
        SelectedOrder = newOrder;
    }

    private void DeleteOrder()
    {
        if (SelectedOrder is null) return;
        if (MessageBox.Show($"確定刪除工單 {SelectedOrder.OrderNumber}？",
            "確認刪除", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
        {
            AllOrders.Remove(SelectedOrder);
            ApplyFilter();
            NotifyCounters();
        }
    }

    private void CompleteOrder()
    {
        if (SelectedOrder is null) return;
        SelectedOrder.CompletedQty = SelectedOrder.PlannedQty;
        SelectedOrder.Status       = WorkOrderStatus.Completed;
        ApplyFilter();
        NotifyCounters();
    }

    // 手動通知計數器 UI 更新（因為 Count 是 computed）
    private void NotifyCounters()
    {
        OnPropertyChanged(nameof(TotalCount));
        OnPropertyChanged(nameof(PendingCount));
        OnPropertyChanged(nameof(InProgressCount));
        OnPropertyChanged(nameof(CompletedCount));
    }
}
