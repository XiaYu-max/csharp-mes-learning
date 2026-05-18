using Microsoft.AspNetCore.Mvc;
using Project07.DTOs;
using Project07.Services;

namespace Project07.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WorkOrdersController : ControllerBase
{
    private readonly IWorkOrderService _service;
    public WorkOrdersController(IWorkOrderService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<List<WorkOrderDto>>> GetAll([FromQuery] string? status = null)
        => Ok(await _service.GetAllAsync(status));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<WorkOrderDto>> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<WorkOrderDto>> Create([FromBody] CreateWorkOrderDto dto)
    {
        var result = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>開始工單（Pending → InProgress）</summary>
    [HttpPost("{id:int}/start")]
    public async Task<ActionResult<WorkOrderDto>> Start(int id)
    {
        var result = await _service.StartAsync(id);
        return result is null ? BadRequest("工單不存在或狀態不允許開始") : Ok(result);
    }

    /// <summary>報工（新增完成數量）</summary>
    [HttpPost("{id:int}/report")]
    public async Task<ActionResult<WorkOrderDto>> Report(int id, [FromBody] ReportWorkOrderDto dto)
    {
        var result = await _service.ReportAsync(id, dto);
        return result is null ? NotFound() : Ok(result);
    }
}
