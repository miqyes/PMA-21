using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using RestApi.Endpoints;
using RestApi.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddStudentStorage(builder.Configuration);

var app = builder.Build();

await app.InitializeStorageAsync();

app.UseStatusCodePages();

app.MapStudentEndpoints();

app.Run();