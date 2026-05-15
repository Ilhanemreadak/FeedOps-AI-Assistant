using FeedOps.Api.Services;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState
                .Where(e => e.Value?.Errors.Count > 0)
                .SelectMany(e => e.Value!.Errors.Select(x => x.ErrorMessage))
                .ToList();
            return new BadRequestObjectResult(new { error = string.Join(" ", errors) });
        };
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "FeedOps AI Assistant", Version = "v1" });
});

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

// Data & analysis services
builder.Services.AddScoped<CsvDataService>();
builder.Services.AddScoped<ProductionAnalysisService>();
builder.Services.AddScoped<InventoryAnalysisService>();
builder.Services.AddScoped<ShipmentAnalysisService>();
builder.Services.AddScoped<QualityAnalysisService>();

// AI safety services (singleton — stateless, regex compiled once)
builder.Services.AddSingleton<SensitiveDataMaskingService>();
builder.Services.AddSingleton<PromptInjectionDetectorService>();
builder.Services.AddSingleton<OutputValidationService>();

// AI orchestration services
builder.Services.AddScoped<AiAuditLogService>();
builder.Services.AddScoped<AiRoutingService>();
builder.Services.AddHttpClient<OllamaService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "FeedOps AI Assistant v1");
    c.RoutePrefix = "swagger";
});

app.UseCors();
app.UseStaticFiles();
app.UseAuthorization();
app.MapControllers();

app.Run();
