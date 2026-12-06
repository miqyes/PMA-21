using Microsoft.Extensions.Options;
using MongoDB.Driver;
using mapping.Models;
using mapping.Settings;

namespace mapping.Services;

public class StudentRepository
{
    private readonly IMongoCollection<Student> _students;

    public StudentRepository(IMongoClient client, IOptions<MongoSettings> options)
    {
        var settings = options.Value;
        _students = client.GetDatabase(settings.Database)
            .GetCollection<Student>(settings.StudentsCollection);
    }

    public async Task CreateAsync(Student student, CancellationToken ct = default)
        => await _students.InsertOneAsync(student, cancellationToken: ct);

    public async Task<Student?> GetByIdAsync(string id, CancellationToken ct = default)
        => await _students.Find(s => s.Id == id).FirstOrDefaultAsync(ct);

    public async Task<List<Student>> GetAllAsync(CancellationToken ct = default)
        => await _students.Find(_ => true).ToListAsync(ct);
}