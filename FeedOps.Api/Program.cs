using FeedOps.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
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

builder.Services.AddScoped<CsvDataService>();
builder.Services.AddScoped<ProductionAnalysisService>();
builder.Services.AddScoped<InventoryAnalysisService>();
builder.Services.AddScoped<ShipmentAnalysisService>();
builder.Services.AddScoped<QualityAnalysisService>();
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
