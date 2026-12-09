using ProvaAPI.API.Middlewares;
using ProvaAPI.Domain.Interfaces;
using ProvaAPI.Infra.Repositories;
using ProvaAPI.Service.Services;

var builder = WebApplication.CreateBuilder(args);

// --- Modo 1: Em memoria (ativo por padrao para rodar direto sem banco) ---
builder.Services.AddScoped<IItemRepository, ItemRepository>();

// --- Modo 2: SQL Server (descomente abaixo e comente a linha acima se a prova usar banco) ---
// var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
//     ?? throw new InvalidOperationException("A connection string 'DefaultConnection' nao foi configurada.");
// builder.Services.AddScoped<IItemRepository>(_ => new ItemSqlRepository(connectionString));

builder.Services.AddScoped<IItemService, ItemService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "ProvaAPI v1");
    });
}

app.UseCors("AllowAll");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapGet("/health", () => Results.Ok(new { status = "API online", timestamp = DateTime.Now }));

app.MapControllers();

app.Run();
