using Microsoft.EntityFrameworkCore;
using restApi;
using System;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=books.db"));

builder.Services.AddScoped<BookStorage>();

var app = builder.Build();

// При запуску створює файл бази і таблицю Books, якщо їх ще нема
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.UseDeveloperExceptionPage();

app.MapControllers();

app.Run();