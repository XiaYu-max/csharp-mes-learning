using Project04.Models;
using System.Windows;
using System.Windows.Controls;

namespace Project04;

/// <summary>
/// Project 04：WPF 基礎（Code-Behind 模式）
///
/// Python 對比：
///   這個檔案相當於 Django views.py，負責處理 UI 邏輯。
///   XAML 相當於 Django template (.html)，只負責排版。
///   Code-Behind 把邏輯混在 UI 層，這就是為什麼 Project05 要學 MVVM。
/// </summary>
public partial class MainWindow : Window
{
    // 儲存所有產品（相當於 Python 的 self.all_products = [...]）
    private List<Product> _allProducts = new();

    public MainWindow()
    {
        InitializeComponent();  // 初始化 XAML 定義的 UI（必須第一行呼叫）
        LoadData();
        InitializeCategoryFilter();
    }

    // ── 資料載入（模擬從資料庫撈資料）───────────────────
    // Python 對比：相當於 Odoo self.env['product.product'].search([])
    private void LoadData()
    {
        _allProducts = new List<Product>
        {
            new() { Id = 1,  Name = "PCB 主板 A型",     Category = "電路板",   UnitPrice = 850m,  StockQuantity = 150, IsActive = true  },
            new() { Id = 2,  Name = "PCB 主板 B型",     Category = "電路板",   UnitPrice = 1200m, StockQuantity = 30,  IsActive = true  },
            new() { Id = 3,  Name = "散熱風扇 60mm",    Category = "散熱器件", UnitPrice = 45m,   StockQuantity = 500, IsActive = true  },
            new() { Id = 4,  Name = "散熱風扇 80mm",    Category = "散熱器件", UnitPrice = 75m,   StockQuantity = 8,   IsActive = true  },
            new() { Id = 5,  Name = "電源供應器 500W",  Category = "電源",     UnitPrice = 650m,  StockQuantity = 80,  IsActive = true  },
            new() { Id = 6,  Name = "電源供應器 750W",  Category = "電源",     UnitPrice = 950m,  StockQuantity = 0,   IsActive = false },
            new() { Id = 7,  Name = "記憶體模組 8GB",   Category = "記憶體",   UnitPrice = 320m,  StockQuantity = 200, IsActive = true  },
            new() { Id = 8,  Name = "記憶體模組 16GB",  Category = "記憶體",   UnitPrice = 580m,  StockQuantity = 120, IsActive = true  },
            new() { Id = 9,  Name = "固態硬碟 256GB",   Category = "儲存器",   UnitPrice = 1100m, StockQuantity = 45,  IsActive = true  },
            new() { Id = 10, Name = "固態硬碟 512GB",   Category = "儲存器",   UnitPrice = 1800m, StockQuantity = 0,   IsActive = true  },
        };

        RefreshGrid();
    }

    private void InitializeCategoryFilter()
    {
        // 取出所有不重複類別，加入下拉選單（相當於 Python list comprehension + set）
        var categories = _allProducts.Select(p => p.Category).Distinct().OrderBy(c => c).ToList();
        categories.Insert(0, "── 所有類別 ──");

        CategoryFilter.ItemsSource = categories;
        CategoryFilter.SelectedIndex = 0;
    }

    // ── Grid 更新與統計 ───────────────────────────────
    private void RefreshGrid()
    {
        // 根據搜尋條件過濾（相當於 Odoo search domain）
        string keyword  = SearchBox.Text.Trim().ToLower();
        string category = CategoryFilter.SelectedIndex > 0
            ? CategoryFilter.SelectedItem?.ToString() ?? ""
            : "";

        // LINQ 過濾（相當於 Python list comprehension）
        var filtered = _allProducts
            .Where(p => (string.IsNullOrEmpty(keyword) || p.Name.ToLower().Contains(keyword))
                     && (string.IsNullOrEmpty(category) || p.Category == category))
            .ToList();

        ProductsGrid.ItemsSource = filtered;
        UpdateStatistics(filtered);
    }

    private void UpdateStatistics(List<Product> filtered)
    {
        int    totalItems  = filtered.Count;
        int    activeCount = filtered.Count(p => p.IsActive);
        int    lowStock    = filtered.Count(p => p.IsLowStock);
        decimal totalValue = filtered.Sum(p => p.TotalValue);

        SubtitleText.Text   = $"顯示 {totalItems} 筆 / 共 {_allProducts.Count} 筆  |  啟用：{activeCount}  |  庫存不足：{lowStock}";
        SummaryText.Text    = $"篩選結果：{totalItems} 項";
        TotalValueText.Text = $"庫存總值：NT${totalValue:#,##0}";
    }

    // ── 事件處理（相當於 Python onclick / onchange 方法）────
    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        => RefreshGrid();

    private void CategoryFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        => RefreshGrid();

    private void ClearFilter_Click(object sender, RoutedEventArgs e)
    {
        SearchBox.Clear();
        CategoryFilter.SelectedIndex = 0;
    }

    private void Refresh_Click(object sender, RoutedEventArgs e)
    {
        LoadData();
        InitializeCategoryFilter();
        SelectionText.Text = "資料已重新整理";
    }

    // 列選取事件（DataGrid 的 SelectionChanged）
    private void ProductsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ProductsGrid.SelectedItem is Product selected)
            SelectionText.Text = $"已選取：{selected.Name}  |  單價：NT${selected.UnitPrice:#,##0}  |  庫存：{selected.StockQuantity} 個  |  庫存總值：NT${selected.TotalValue:#,##0}";
    }
}
