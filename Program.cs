using Microsoft.EntityFrameworkCore;
using WebApplic.Context;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<StudentDb>(options => options.UseNpgsql("Host=localhost;Port=5432;Database=students_db;Username=admin;Password=password"));
builder.Services.AddControllers();

WebApplication app = builder.Build();

app.MapControllers();

app.Run("http://*:8888");