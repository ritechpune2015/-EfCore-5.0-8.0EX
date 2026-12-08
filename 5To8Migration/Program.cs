using _5To8Migration.Models;
using _5To8Migration.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
//we configure 

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContextPool<CompanyContext>(opt => opt.UseSqlServer(builder.Configuration.GetConnectionString("scon")));

builder.Services.AddScoped<IProduct, ProductRepo>();

var app = builder.Build();
//register middleware 
app.MapDefaultControllerRoute();
app.Run();
