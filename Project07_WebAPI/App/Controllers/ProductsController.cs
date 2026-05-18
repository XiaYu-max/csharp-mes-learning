using Microsoft.AspNetCore.Mvc;
using Project07.DTOs;
using Project07.Services;

namespace Project07.Controllers;

/// <summary>
/// 產品 API Controller
///
/// Python / Odoo 對比：
///   [ApiController]      = Odoo 的 @http.route(..., type='json')
///   [Route("api/[controller]")] = URL 路由（/api/products）
///   每個方法                = Odoo 的 @api.model 或 @http.route 方法
///   IActionResult 回傳值   = Odoo 的 http.Response 或 return {...}
///
/// HTTP 動詞對應：
///   GET    = Odoo search / read
///   POST   = Odoo create
///   PUT    = Odoo write
///   DELETE = Odoo unlink
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _service;

    // Dependency Injection：ASP.NET Core 自動注入（相當於 Odoo 的 self.env）
    public ProductsController(IProductService service) => _service = service;

    /// <summary>取得所有產品（支援篩選）</summary>
    /// <remarks>
    /// GET /api/products
    /// GET /api/products?category=電路板
    /// GET /api/products?keyword=PCB
    /// </remarks>
    [HttpGet]
    public async Task<ActionResult<List<ProductDto>>> GetAll(
        [FromQuery] string? category = null,
        [FromQuery] string? keyword  = null)
    {
        var result = await _service.GetAllAsync(category, keyword);
        return Ok(result);   // 200 OK + JSON
    }

    /// <summary>取得單一產品</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDto>> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
        return result is null ? NotFound() : Ok(result);  // 404 or 200
    }

    /// <summary>取得庫存統計摘要</summary>
    [HttpGet("summary")]
    public async Task<ActionResult<ProductSummaryDto>> GetSummary()
        => Ok(await _service.GetSummaryAsync());

    /// <summary>新增產品</summary>
    [HttpPost]
    public async Task<ActionResult<ProductDto>> Create([FromBody] CreateProductDto dto)
    {
        var result = await _service.CreateAsync(dto);
        // 201 Created + Location header（RESTful 標準）
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>更新產品</summary>
    [HttpPut("{id:int}")]
    public async Task<ActionResult<ProductDto>> Update(int id, [FromBody] UpdateProductDto dto)
    {
        var result = await _service.UpdateAsync(id, dto);
        return result is null ? NotFound() : Ok(result);
    }

    /// <summary>刪除產品</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _service.DeleteAsync(id);
        return success ? NoContent() : NotFound();  // 204 or 404
    }
}
