using Project09.Client.Models;
using System.Net.Http.Json;

namespace Project09.Client.Services;

/// <summary>
/// 透過 HTTP 呼叫後端 API 的服務層
///
/// Python / Odoo 對比：
///   相當於 Odoo XML-RPC 或 requests.get/post 呼叫外部 API。
///   在 Python 中：
///     import requests
///     response = requests.get("http://api/products")
///     products = response.json()
///
///   在 C# 中（async/await 語法幾乎相同概念）：
///     var response = await _http.GetAsync("/api/products");
///     var products = await response.Content.ReadFromJsonAsync&lt;List&lt;ProductDto&gt;&gt;();
/// </summary>
public class ProductApiService
{
    private readonly HttpClient _http;

    // HttpClient 由外部注入（不要在這裡 new HttpClient，會造成連線問題）
    public ProductApiService(HttpClient http) => _http = http;

    // ── GET /api/products ────────────────────────────
    // async Task<T> = Python 的 async def → return T
    public async Task<List<ProductDto>> GetAllAsync()
    {
        // ReadFromJsonAsync：自動把 JSON 反序列化成 C# 物件
        // Python 對比：response.json()
        return await _http.GetFromJsonAsync<List<ProductDto>>("api/products")
               ?? new List<ProductDto>();
    }

    public async Task<ProductDto?> GetByIdAsync(int id)
        => await _http.GetFromJsonAsync<ProductDto>($"api/products/{id}");

    // ── POST /api/products ──────────────────────────
    public async Task<ProductDto?> CreateAsync(CreateProductDto dto)
    {
        // PostAsJsonAsync：自動把 C# 物件序列化成 JSON，然後 POST
        // Python 對比：requests.post(url, json=dto)
        var response = await _http.PostAsJsonAsync("api/products", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<ProductDto>();
    }

    // ── PUT /api/products/{id} ───────────────────────
    public async Task<bool> UpdateAsync(int id, object dto)
    {
        var response = await _http.PutAsJsonAsync($"api/products/{id}", dto);
        return response.IsSuccessStatusCode;
    }

    // ── DELETE /api/products/{id} ───────────────────
    public async Task<bool> DeleteAsync(int id)
    {
        var response = await _http.DeleteAsync($"api/products/{id}");
        return response.IsSuccessStatusCode;
    }
}

public class WorkOrderApiService
{
    private readonly HttpClient _http;
    public WorkOrderApiService(HttpClient http) => _http = http;

    public async Task<List<WorkOrderDto>> GetAllAsync(string? status = null)
    {
        var url = string.IsNullOrEmpty(status) ? "api/workorders" : $"api/workorders?status={status}";
        return await _http.GetFromJsonAsync<List<WorkOrderDto>>(url) ?? new();
    }

    public async Task<WorkOrderDto?> CreateAsync(CreateWorkOrderDto dto)
    {
        var response = await _http.PostAsJsonAsync("api/workorders", dto);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<WorkOrderDto>();
    }

    public async Task<WorkOrderDto?> StartAsync(int id)
    {
        var response = await _http.PostAsync($"api/workorders/{id}/start", null);
        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<WorkOrderDto>()
            : null;
    }

    public async Task<WorkOrderDto?> ReportAsync(int id, int quantity)
    {
        var response = await _http.PostAsJsonAsync($"api/workorders/{id}/report", new ReportWorkOrderDto(quantity));
        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<WorkOrderDto>()
            : null;
    }
}
