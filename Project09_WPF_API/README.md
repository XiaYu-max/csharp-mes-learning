# Project 09 — WPF 客戶端 + Web API 整合

## 學習目標
- 從 WPF 呼叫 ASP.NET Core REST API（即前後端分離）
- 學習 `async / await`（C# 非同步核心語法）
- 實作 `AsyncRelayCommand`（非同步版 Command）
- 使用 `Microsoft.Extensions.DependencyInjection` 作為 DI 容器

---

## Python / Odoo 對比

| 概念             | Python                               | C#                                        |
|------------------|--------------------------------------|-------------------------------------------|
| HTTP 請求        | `requests.get("http://...")`         | `await http.GetFromJsonAsync<T>("...")`   |
| 非同步函式       | `async def load(): ...`              | `async Task LoadAsync() { ... }`          |
| 等待結果         | `await asyncio.gather(...)`          | `await Task.WhenAll(...)`                 |
| DI 容器          | `dependency_injector` / Odoo env     | `services.AddHttpClient<T>(...)`          |
| JSON 反序列化    | `response.json()`                    | `GetFromJsonAsync<T>()` 自動反序列化      |

---

## 快速開始

### 1. 先啟動後端 API（Project07）

```bash
cd Learning/Project07_WebAPI/App
dotnet run
# API 啟動於 http://localhost:5000
```

### 2. 啟動 WPF 客戶端（新終端機）

```bash
cd Learning/Project09_WPF_API/Client
dotnet run
```

---

## 專案結構

```
Client/
├── Client.csproj              ← WPF + MaterialDesign + HttpClient
├── App.xaml / App.xaml.cs     ← DI 容器設定（AddHttpClient）
├── MainWindow.xaml / .cs      ← 主視窗（Tab 切換）
├── Models/
│   └── Dtos.cs                ← 與 Server 相同的 record DTO
├── Services/
│   └── ApiServices.cs         ← ProductApiService / WorkOrderApiService
└── ViewModels/
    ├── Base.cs                ← BaseViewModel + RelayCommand + AsyncRelayCommand
    └── MainViewModel.cs       ← 整合 async 呼叫的主 ViewModel
```

---

## 核心概念：async/await

```csharp
// ❌ 同步（會凍結 UI，相當於 Python 在 UI 執行緒執行 requests.get）
private void LoadProducts()
{
    var result = _service.GetAll(); // 阻塞！
    Products = result;
}

// ✅ 非同步（UI 不會凍結）
private async Task LoadProductsAsync()
{
    IsLoading = true;
    var result = await _service.GetAllAsync(); // 等待時不阻塞
    Products = result ?? new();
    IsLoading = false;
}
```

---

## 關鍵套件說明

| 套件                                     | 用途                          |
|------------------------------------------|-------------------------------|
| `Microsoft.Extensions.Http`              | `IHttpClientFactory` / HttpClient DI 管理 |
| `System.Net.Http.Json`（內建）           | `GetFromJsonAsync` / `PostAsJsonAsync` |
| `Microsoft.Extensions.DependencyInjection` | 建立 DI ServiceProvider      |
| `MaterialDesignThemes`                   | UI 風格                       |
