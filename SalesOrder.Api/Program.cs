using Microsoft.EntityFrameworkCore;
using SalesOrder.Api.Contexts;
using SalesOrder.Api.Repositories;
using SalesOrder.Api.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// reading the database connection address
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// registering a service with spesific lifetime in a Dependency Injection (DI) container
builder.Services.AddScoped<IProductService, ProductService>();

// registering a repository with spesific lifetime in a Dependency Injection (DI) container
builder.Services.AddTransient<IProductRepository, ProductRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
