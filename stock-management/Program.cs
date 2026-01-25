using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using stock_management.Aplication.Services;
using stock_management.Domain.Interfaces.Repository;
using stock_management.Domain.Interfaces.Services;
using stock_management.Repository.database;
using stock_management.Repository.Repository;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowMySpecificOrigins",
        builder => builder
            .WithOrigins("*")
            .AllowAnyHeader() 
            .AllowAnyMethod());
});

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo { Title = "Api do gerenciado de estoque", Version =  "v1" });
});

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseMySql(
        builder.Configuration.GetConnectionString("Default"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("Default"))
      );
});

builder.Services.AddTransient<IProductService, ProductService>();
builder.Services.AddTransient<IProductRepository, ProductRepository>();
builder.Services.AddTransient<IProductSaleService, ProductSaleService>();
builder.Services.AddTransient<IProductSaleRepository, ProductSaleRepository>();

var app = builder.Build();

app.Use(async (context, next) =>
{
    context.Response.Headers.Append("Referrer-Policy", "strict-origin-when-cross-origin");
    await next();
});


app.UseRouting();
app.UseCors("AllowMySpecificOrigins");

app.UseAuthorization();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Api do gerenciado de estoque");
});

// app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();


app.Run();
