using EquipmentSimulator.Api.Services;
using EquipmentSimulator.Api.Hubs;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------
// 1. Add services to DI container
// ---------------------------

// Controllers
builder.Services.AddControllers();

// Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Equipment Simulator API",
        Version = "v1",
        Description = "API для симуляции работы зондовой станции"
    });
});

// CORS для разрешения запросов от WPF приложения
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// SignalR
builder.Services.AddSignalR();

// Сервисы
builder.Services.AddSingleton<IEquipmentService, EquipmentService>();
builder.Services.AddHostedService<EquipmentBackgroundService>();

// ---------------------------
// 2. Build the app
// ---------------------------
var app = builder.Build();

// ---------------------------
// 3. Configure middleware
// ---------------------------

// Swagger (только в Development)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// CORS
app.UseCors("AllowAll");

// Authorization (если нужно)
app.UseAuthorization();

// Map controllers
app.MapControllers();

// Map SignalR hubs
app.MapHub<EquipmentHub>("/equipmentHub");

// ---------------------------
// 4. Run the app
// ---------------------------
app.Run();
