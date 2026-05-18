using Project09.Client.Models;
using Project09.Client.Services;
using System.Collections.ObjectModel;
using System.Windows;

namespace Project09.Client.ViewModels;

/// <summary>
/// 主視窗 ViewModel（整合 API 呼叫）
///
/// 核心概念：async/await
///   Python 對比：
///     async def load_products(self):
///         products = await api.get_products()
///         self.products = products
///
///   C# 版本：
///     private async Task LoadProductsAsync()
///     {
///         Products = await _productService.GetAllAsync();
///     }
///
///   差異：C# 的 await 在 WPF 中自動切回 UI 執行緒，不需要額外處理（Python 有 GIL 問題）
/// </summary>
public class MainViewModel : BaseViewModel
{
    private readonly ProductApiService  _productService;
    private readonly WorkOrderApiService _workOrderService;

    // ── 狀態屬性 ─────────────────────────────────────
    private bool   _isLoading;
    private string _statusMessage = "就緒";
    private string _activeTab = "Products";

    public bool   IsLoading      { get => _isLoading;      set => SetProperty(ref _isLoading, value); }
    public string StatusMessage  { get => _statusMessage;  set => SetProperty(ref _statusMessage, value); }
    public string ActiveTab      { get => _activeTab;      set => SetProperty(ref _activeTab, value); }

    // ── 資料集合 ─────────────────────────────────────
    public ObservableCollection<ProductDto>   Products   { get; } = new();
    public ObservableCollection<WorkOrderDto> WorkOrders { get; } = new();

    // ── 選取狀態 ─────────────────────────────────────
    private ProductDto?   _selectedProduct;
    private WorkOrderDto? _selectedWorkOrder;

    public ProductDto?   SelectedProduct   { get => _selectedProduct;   set => SetProperty(ref _selectedProduct, value); }
    public WorkOrderDto? SelectedWorkOrder { get => _selectedWorkOrder; set => SetProperty(ref _selectedWorkOrder, value); }

    // ── 統計 ──────────────────────────────────────────
    public int     TotalProducts   => Products.Count;
    public int     LowStockCount   => Products.Count(p => p.StockQuantity < 50);
    public int     ActiveWorkOrders=> WorkOrders.Count(w => w.Status == "InProgress");
    public decimal TotalValue      => Products.Sum(p => p.TotalValue);

    // ── 命令（async 版本）──────────────────────────────
    public AsyncRelayCommand LoadProductsCommand  { get; }
    public AsyncRelayCommand LoadWorkOrdersCommand{ get; }
    public AsyncRelayCommand AddProductCommand    { get; }
    public AsyncRelayCommand StartWorkOrderCommand{ get; }

    public MainViewModel(ProductApiService productService, WorkOrderApiService workOrderService)
    {
        _productService   = productService;
        _workOrderService = workOrderService;

        LoadProductsCommand   = new AsyncRelayCommand(LoadProductsAsync);
        LoadWorkOrdersCommand = new AsyncRelayCommand(LoadWorkOrdersAsync);
        AddProductCommand     = new AsyncRelayCommand(AddProductAsync);
        StartWorkOrderCommand = new AsyncRelayCommand(StartWorkOrderAsync,
            () => SelectedWorkOrder?.Status == "Pending");

        // 啟動時自動載入
        _ = LoadProductsAsync();
        _ = LoadWorkOrdersAsync();
    }

    // ── async 方法（呼叫 API）────────────────────────
    private async Task LoadProductsAsync()
    {
        IsLoading = true;
        StatusMessage = "載入產品中...";
        try
        {
            var list = await _productService.GetAllAsync();
            Products.Clear();
            foreach (var p in list) Products.Add(p);
            OnPropertyChanged(nameof(TotalProducts));
            OnPropertyChanged(nameof(LowStockCount));
            OnPropertyChanged(nameof(TotalValue));
            StatusMessage = $"已載入 {Products.Count} 個產品";
        }
        catch (Exception ex)
        {
            StatusMessage = $"❌ 載入失敗：{ex.Message}（請確認 API 已啟動於 http://localhost:5000）";
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task LoadWorkOrdersAsync()
    {
        try
        {
            var list = await _workOrderService.GetAllAsync();
            WorkOrders.Clear();
            foreach (var wo in list) WorkOrders.Add(wo);
            OnPropertyChanged(nameof(ActiveWorkOrders));
        }
        catch (Exception ex)
        {
            StatusMessage = $"❌ 工單載入失敗：{ex.Message}";
        }
    }

    private async Task AddProductAsync()
    {
        var dto = new CreateProductDto("新產品", "未分類", 100m, 100);
        var result = await _productService.CreateAsync(dto);
        if (result is not null)
        {
            Products.Add(result);
            OnPropertyChanged(nameof(TotalProducts));
            StatusMessage = $"✅ 已新增：{result.Name}";
        }
    }

    private async Task StartWorkOrderAsync()
    {
        if (SelectedWorkOrder is null) return;
        var result = await _workOrderService.StartAsync(SelectedWorkOrder.Id);
        if (result is not null)
        {
            var idx = WorkOrders.IndexOf(SelectedWorkOrder);
            WorkOrders[idx] = result;
            StatusMessage = $"✅ 工單 {result.OrderNumber} 已開始";
        }
    }
}
