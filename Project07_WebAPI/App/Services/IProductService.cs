using Project07.DTOs;

namespace Project07.Services;

public interface IProductService
{
    Task<List<ProductDto>>    GetAllAsync(string? category = null, string? keyword = null);
    Task<ProductDto?>         GetByIdAsync(int id);
    Task<ProductDto>          CreateAsync(CreateProductDto dto);
    Task<ProductDto?>         UpdateAsync(int id, UpdateProductDto dto);
    Task<bool>                DeleteAsync(int id);
    Task<ProductSummaryDto>   GetSummaryAsync();
}
