using Microsoft.EntityFrameworkCore;
using Project07.Data;
using Project07.Services;

var builder = WebApplication.CreateBuilder(args);

// ── 服務註冊（相當於 Odoo 的 __init__.py 匯入模組）──────
builder.Services.AddControllers();

// Swagger：開發時自動產生 API 文件介面
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "MES API（Project 07）", Version = "v1" });
});

// EF Core SQLite
builder.Services.AddDbContext<MesDbContext>(opt =>
    opt.UseSqlite("Data Source=mes_api.db"));

// Dependency Injection（相當於 Odoo 的 env 自動注入）
// Scoped = 每個 HTTP 請求建立一個實例（最常用）
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IWorkOrderService, WorkOrderService>();

// CORS（允許 WPF / 瀏覽器呼叫此 API）
builder.Services.AddCors(opt =>
    opt.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

// ── 中介層管線（Middleware Pipeline）────────────────────
// Odoo 對比：相當於設定 http.request 的處理順序
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.MapControllers();

// 確保資料庫存在並套用 Seed Data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<MesDbContext>();
    await db.Database.EnsureCreatedAsync();
}

Console.WriteLine("🚀 MES API 已啟動！");
Console.WriteLine("   Swagger：http://localhost:5000/swagger");

await app.RunAsync();
