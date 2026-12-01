using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using RestApi.Data;
using RestApi.Models;

namespace RestApi.Storage;

public sealed class PostgresStudentRepository(AppDbContext db) : IStudentRepository
{
    public Task<Student?> GetAsync(Guid id, CancellationToken ct) => ExecuteAsync<Student?>(() => db.Students.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id, ct));

   public Task<IReadOnlyList<Student>> GetAllAsync(CancellationToken ct) =>ExecuteAsync<IReadOnlyList<Student>>(async () => await db.Students.AsNoTracking().OrderBy(s => s.CreatedAt).ToListAsync(ct));

    public Task CreateAsync(Student student, CancellationToken ct) =>
        ExecuteAsync<bool>(async () =>
        {
            db.Students.Add(student);
            await db.SaveChangesAsync(ct);
            return true;
        });

    public Task<Student?> UpdateAsync(Guid id, Action<Student> apply, CancellationToken ct) =>
        ExecuteAsync<Student?>(async () =>
        {
            var student = await db.Students.FirstOrDefaultAsync(s => s.Id == id, ct);
            if (student is null) return null;

            apply(student);
            await db.SaveChangesAsync(ct);
            return student;
        });

    public Task<bool> DeleteAsync(Guid id, CancellationToken ct) =>
        ExecuteAsync<bool>(async () =>
            await db.Students.Where(s => s.Id == id).ExecuteDeleteAsync(ct) > 0);

    private static async Task<T> ExecuteAsync<T>(Func<Task<T>> action)
    {
        try
        {
            return await action();
        }
        catch (Exception ex) when (ex is DbUpdateException or NpgsqlException)
        {
            throw new StorageException("Database error.", ex);
        }
    }
}