using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using mapping.Dtos;
using mapping.Mapping;
using mapping.Services;

namespace mapping.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/xml")]
public class StudentsController : ControllerBase
{
    private readonly StudentRepository _repository;

    public StudentsController(StudentRepository repository) => _repository = repository;

    [HttpPost]
    [Consumes("application/json")]
    public async Task<ActionResult<StudentResponse>> Create(
        [FromBody] CreateStudentRequest request, CancellationToken ct)
    {
        var student = StudentMapper.ToEntity(request);

        student.AverageGrade = student.Grades.Count == 0
            ? 0
            : Math.Round(student.Grades.Average(g => g.Score), 2);
        student.CreatedAt = DateTime.UtcNow;

        await _repository.CreateAsync(student, ct);

        var response = StudentMapper.ToResponse(student);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<StudentResponse>> GetById(string id, CancellationToken ct)
    {
        if (!ObjectId.TryParse(id, out _))
            return BadRequest();

        var student = await _repository.GetByIdAsync(id, ct);
        return student is null ? NotFound() : StudentMapper.ToResponse(student);
    }

    [HttpGet]
    public async Task<ActionResult<List<StudentResponse>>> GetAll(CancellationToken ct)
    {
        var students = await _repository.GetAllAsync(ct);
        return students.Select(StudentMapper.ToResponse).ToList();
    }
}