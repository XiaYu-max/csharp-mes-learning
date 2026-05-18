using Microsoft.EntityFrameworkCore;
using Project11.Server.Data;
using Project11.Server.Services;

var builder = WebApplication.CreateBuilder(args);

// ── 服務注冊（DI Container） ─────────────────────────
builder.Services.AddDbContext<MesDbContext>(opt =>
    opt.UseSqlite("Data Source=mes_p11.db"));

builder.Services.AddScoped<IProductService,   ProductService>();
builder.Services.AddScoped<IWorkOrderService, WorkOrderService>();
builder.Services.AddScoped<DashboardService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(opt =>
    opt.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

var app = builder.Build();

// ── 初始化 DB ────────────────────────────────────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<MesDbContext>();
    db.Database.Migrate();
}

// ── Middleware ────────────────────────────────────────
app.UseSwagger();
app.UseSwaggerUI();
app.UseCors();
app.MapControllers();

Console.WriteLine("═══════════════════════════════════════════");
Console.WriteLine("  Project 11 — 完整 MES 後端 API");
Console.WriteLine("  Swagger: http://localhost:5001/swagger");
Console.WriteLine("═══════════════════════════════════════════");

app.Run("http://localhost:5001");
