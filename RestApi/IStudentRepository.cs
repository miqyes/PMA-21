using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using RestApi.Models;

namespace RestApi.Storage;

public interface IStudentRepository
{
    Task<Student?> GetAsync(Guid id, CancellationToken ct);
    Task<IReadOnlyList<Student>> GetAllAsync(CancellationToken ct);
    Task CreateAsync(Student student, CancellationToken ct);
    Task<Student?> UpdateAsync(Guid id, Action<Student> apply, CancellationToken ct);
    Task<bool> DeleteAsync(Guid id, CancellationToken ct);
}