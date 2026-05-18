using Microsoft.AspNetCore.Mvc;
using Project11.Server.DTOs;
using Project11.Server.Services;

namespace Project11.Server.Controllers;

// ── Products Controller ───────────────────────────────
[ApiController, Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _svc;
    public ProductsController(IProductService svc) => _svc = svc;

    [HttpGet]           public async Task<IActionResult> GetAll()              => Ok(await _svc.GetAllAsync());
    [HttpGet("{id}")]   public async Task<IActionResult> GetById(int id)       => (await _svc.GetByIdAsync(id)) is {} p ? Ok(p) : NotFound();
    [HttpPost]          public async Task<IActionResult> Create([FromBody] CreateProductDto dto) => CreatedAtAction(nameof(GetById), new { id = (await _svc.CreateAsync(dto)).Id }, await _svc.CreateAsync(dto));
    [HttpPut("{id}")]   public async Task<IActionResult> Update(int id, [FromBody] UpdateProductDto dto) => (await _svc.UpdateAsync(id, dto)) is {} p ? Ok(p) : NotFound();
    [HttpDelete("{id}")] public async Task<IActionResult> Delete(int id)      => (await _svc.DeleteAsync(id)) ? NoContent() : NotFound();
}

// ── WorkOrders Controller ─────────────────────────────
[ApiController, Route("api/[controller]")]
public class WorkOrdersController : ControllerBase
{
    private readonly IWorkOrderService _svc;
    public WorkOrdersController(IWorkOrderService svc) => _svc = svc;

    [HttpGet]           public async Task<IActionResult> GetAll()              => Ok(await _svc.GetAllAsync());
    [HttpGet("{id}")]   public async Task<IActionResult> GetById(int id)       => (await _svc.GetByIdAsync(id)) is {} w ? Ok(w) : NotFound();
    [HttpPost]          public async Task<IActionResult> Create([FromBody] CreateWorkOrderDto dto) { var w = await _svc.CreateAsync(dto); return CreatedAtAction(nameof(GetById), new { id = w.Id }, w); }
    [HttpPost("{id}/start")]    public async Task<IActionResult> Start(int id)   => (await _svc.StartAsync(id)) is {} w ? Ok(w) : BadRequest("無法開始此工單");
    [HttpPost("{id}/progress")] public async Task<IActionResult> UpdateProgress(int id, [FromBody] UpdateProgressDto dto) => (await _svc.UpdateProgressAsync(id, dto)) is {} w ? Ok(w) : NotFound();
    [HttpPost("{id}/complete")] public async Task<IActionResult> Complete(int id) => (await _svc.CompleteAsync(id)) is {} w ? Ok(w) : NotFound();
}

// ── Dashboard Controller ──────────────────────────────
[ApiController, Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly DashboardService _svc;
    public DashboardController(DashboardService svc) => _svc = svc;

    [HttpGet] public async Task<IActionResult> Get() => Ok(await _svc.GetAsync());
}
