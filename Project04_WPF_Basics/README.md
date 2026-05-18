# Project 04：WPF 基礎介面

> 🎯 **目標**：建立第一個 WPF 視窗程式，理解 XAML 語法與 DataGrid 綁定  
> 📁 **類型**：WPF App（net8.0-windows）  
> 🤖 **建立方式**：自動生成，直接執行

---

## 🐍 Python 開發者快速對比

| 你熟悉的 | WPF 對應 |
|---------|---------|
| Django HTML Template | XAML |
| HTML `<div>`, `<table>` | XAML `<Grid>`, `<DataGrid>` |
| CSS `class=` | XAML `Style` / `x:Key` |
| Jinja2 `{{ variable }}` | XAML `{Binding PropertyName}` |
| `{{ for item in list }}` | DataGrid `ItemsSource="{Binding Items}"` |
| Python event handler `def on_click():` | C# `void Button_Click(object sender, ...)` |

> **重要**：VS Code 沒有 WPF 視覺設計器，但你可以直接編輯 XAML 文字，`dotnet run` 就能看到結果。

---

## 如何執行

```bash
cd c:\Users\user\Desktop\git_project\repo\Learning\Project04_WPF_Basics\App
dotnet run
```

視窗應該出現 MES 產品庫存列表。

---

## 專案結構

```
App/
├── App.csproj            ← WPF 專案設定（UseWPF=true）
├── App.xaml              ← 應用程式入口（設定全域資源）
├── App.xaml.cs           ← App 的 C# 程式
├── MainWindow.xaml       ← 主視窗 UI（XAML）
├── MainWindow.xaml.cs    ← 主視窗邏輯（C#）
└── Models/
    └── Product.cs        ← 產品資料模型
```

---

## XAML 核心觀念

### Grid 版面配置（像 HTML table）

```xml
<Grid>
    <Grid.RowDefinitions>
        <RowDefinition Height="Auto"/>   <!-- 自動高度 -->
        <RowDefinition Height="*"/>      <!-- 剩餘空間（等同 flex: 1） -->
        <RowDefinition Height="40"/>     <!-- 固定 40px -->
    </Grid.RowDefinitions>

    <TextBlock Grid.Row="0" Text="標題"/>  <!-- 放在第 0 列 -->
    <DataGrid  Grid.Row="1"/>             <!-- 放在第 1 列 -->
</Grid>
```

### Data Binding（資料繫結）

```xml
<!-- XAML 宣告綁定：UI 自動顯示 C# 物件的屬性 -->
<TextBlock Text="{Binding ProductName}"/>
<DataGrid ItemsSource="{Binding Products}"/>
```

```csharp
// C# 設定資料來源
ProductsGrid.ItemsSource = new List<Product> { ... };
```

---

## 練習題

### 練習 1：新增欄位
在 DataGrid 加入一個「是否啟用」欄位，顯示 `✅ 啟用` 或 `❌ 停用`。

### 練習 2：過濾功能
讓搜尋框能夠即時過濾 DataGrid 的資料（只顯示名稱包含搜尋文字的產品）。

### 練習 3：選取事件
在 DataGrid 下方加一個 `TextBlock`，當使用者點選某一列時，顯示「已選取：{產品名稱}」。

---

## 完成後的下一步

告訴 AI：「Project04 完成，進入 Project05（WPF MVVM）」
