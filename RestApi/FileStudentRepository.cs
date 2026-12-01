using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using RestApi.Models;

namespace RestApi.Storage;

public sealed class FileStudentRepository : IStudentRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web) { WriteIndented = true };

    private readonly string _directory;
    private readonly SemaphoreSlim _lock = new(1, 1); 

    public FileStudentRepository(IConfiguration configuration, IHostEnvironment env)
    {
        var configured = configuration["Storage:Directory"] ?? "data";
        _directory = Path.IsPathRooted(configured) ? configured : Path.Combine(env.ContentRootPath, configured);

        Directory.CreateDirectory(_directory);
    }
    
    private string PathFor(Guid id) => Path.Combine(_directory, $"{id:D}.json");

    public async Task<Student?> GetAsync(Guid id, CancellationToken ct)
    {
        await _lock.WaitAsync(ct);
        try { return await ReadAsync(PathFor(id), ct); }
        finally { _lock.Release(); }
    }

    public async Task<IReadOnlyList<Student>> GetAllAsync(CancellationToken ct)
    {
        await _lock.WaitAsync(ct);
        try
        {
            var result = new List<Student>();
            foreach (var file in Directory.EnumerateFiles(_directory, "*.json"))
            {
                var student = await ReadAsync(file, ct);
                if (student is not null) result.Add(student);
            }
            return result;
        }
        finally { _lock.Release(); }
    }

    public async Task CreateAsync(Student student, CancellationToken ct)
    {
        await _lock.WaitAsync(ct);
        try { await WriteAsync(PathFor(student.Id), student, ct); }
        finally { _lock.Release(); }
    }

    public async Task<Student?> UpdateAsync(Guid id, Action<Student> apply, CancellationToken ct)
    {
        await _lock.WaitAsync(ct);
        try
        {
            var path = PathFor(id);
            var student = await ReadAsync(path, ct);
            if (student is null) return null;

            apply(student);
            await WriteAsync(path, student, ct);
            return student;
        }
        finally { _lock.Release(); }
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct)
    {
        await _lock.WaitAsync(ct);
        try
        {
            var path = PathFor(id);
            if (!File.Exists(path)) return false;

            File.Delete(path);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new StorageException("Failed to delete the file.", ex);
        }
        finally { _lock.Release(); }
    }

    private static async Task<Student?> ReadAsync(string path, CancellationToken ct)
    {
        if (!File.Exists(path)) return null;

        try
        {
            await using var stream = File.OpenRead(path);
            return await JsonSerializer.DeserializeAsync<Student>(stream, JsonOptions, ct);
        }
        catch (JsonException ex)
        {
            throw new StorageException($"File '{Path.GetFileName(path)}' is corrupted.", ex);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new StorageException("Failed to read the file.", ex);
        }
    }

    private static async Task WriteAsync(string path, Student student, CancellationToken ct)
    {
        var tempPath = path + ".tmp";
        try
        {
            await using (var stream = File.Create(tempPath))
            {
                await JsonSerializer.SerializeAsync(stream, student, JsonOptions, ct);
            }
            File.Move(tempPath, path, overwrite: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            if (File.Exists(tempPath)) File.Delete(tempPath);
            throw new StorageException("Failed to write the file.", ex);
        }
    }
}