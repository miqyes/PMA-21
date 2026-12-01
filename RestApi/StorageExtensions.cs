using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RestApi.Data;
using RestApi.Storage;

namespace RestApi.Extensions;

public static class StorageExtensions
{
    private static bool UsePostgres(IConfiguration configuration) =>
        string.Equals(configuration["Storage:Provider"], "Postgres", StringComparison.OrdinalIgnoreCase);

    public static IServiceCollection AddStudentStorage(this IServiceCollection services, IConfiguration configuration)
    {
        if (UsePostgres(configuration))
        {
            var connectionString = configuration.GetConnectionString("Postgres") ?? throw new InvalidOperationException("ConnectionStrings:Postgres is not configured.");

            services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));
            services.AddScoped<IStudentRepository, PostgresStudentRepository>();
        }
        else
        {
            services.AddSingleton<IStudentRepository, FileStudentRepository>();
        }

        return services;
    }

    public static async Task InitializeStorageAsync(this WebApplication app)
    {
        if (!UsePostgres(app.Configuration)) return;

        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.EnsureCreatedAsync();
    }
}