using Project11.Client.Models;
using System.Net.Http.Json;

namespace Project11.Client.Services;

public class ProductApiService
{
    private readonly HttpClient _http;
    public ProductApiService(HttpClient http) => _http = http;

    public Task<List<ProductDto>?> GetAllAsync()         => _http.GetFromJsonAsync<List<ProductDto>>("api/products");
    public Task<ProductDto?>       GetByIdAsync(int id)  => _http.GetFromJsonAsync<ProductDto>($"api/products/{id}");
    public async Task<ProductDto?> CreateAsync(CreateProductDto dto)
    {
        var r = await _http.PostAsJsonAsync("api/products", dto);
        return r.IsSuccessStatusCode ? await r.Content.ReadFromJsonAsync<ProductDto>() : null;
    }
    public async Task<ProductDto?> UpdateAsync(int id, UpdateProductDto dto)
    {
        var r = await _http.PutAsJsonAsync($"api/products/{id}", dto);
        return r.IsSuccessStatusCode ? await r.Content.ReadFromJsonAsync<ProductDto>() : null;
    }
    public async Task<bool> DeleteAsync(int id)
    {
        var r = await _http.DeleteAsync($"api/products/{id}");
        return r.IsSuccessStatusCode;
    }
}

public class WorkOrderApiService
{
    private readonly HttpClient _http;
    public WorkOrderApiService(HttpClient http) => _http = http;

    public Task<List<WorkOrderDto>?> GetAllAsync() => _http.GetFromJsonAsync<List<WorkOrderDto>>("api/workorders");
    public async Task<WorkOrderDto?> CreateAsync(CreateWorkOrderDto dto)
    {
        var r = await _http.PostAsJsonAsync("api/workorders", dto);
        return r.IsSuccessStatusCode ? await r.Content.ReadFromJsonAsync<WorkOrderDto>() : null;
    }
    public async Task<WorkOrderDto?> StartAsync(int id)
    {
        var r = await _http.PostAsync($"api/workorders/{id}/start", null);
        return r.IsSuccessStatusCode ? await r.Content.ReadFromJsonAsync<WorkOrderDto>() : null;
    }
    public async Task<WorkOrderDto?> UpdateProgressAsync(int id, int completedQty)
    {
        var r = await _http.PostAsJsonAsync($"api/workorders/{id}/progress", new UpdateProgressDto(completedQty));
        return r.IsSuccessStatusCode ? await r.Content.ReadFromJsonAsync<WorkOrderDto>() : null;
    }
    public async Task<WorkOrderDto?> CompleteAsync(int id)
    {
        var r = await _http.PostAsync($"api/workorders/{id}/complete", null);
        return r.IsSuccessStatusCode ? await r.Content.ReadFromJsonAsync<WorkOrderDto>() : null;
    }
}

public class DashboardApiService
{
    private readonly HttpClient _http;
    public DashboardApiService(HttpClient http) => _http = http;
    public Task<DashboardDto?> GetAsync() => _http.GetFromJsonAsync<DashboardDto>("api/dashboard");
}
