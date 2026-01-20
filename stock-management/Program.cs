using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using stock_management.Aplication.Services;
using stock_management.Domain.Interfaces.Repository;
using stock_management.Domain.Interfaces.Services;
using stock_management.Repository.database;
using stock_management.Repository.Repository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddOpenApi();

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

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Api do gerenciado de estoque");
});

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();


app.Run();
