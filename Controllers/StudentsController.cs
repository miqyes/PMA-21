using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiStudents.Data;
using ApiStudents.Models;

namespace ApiStudents.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly StudentDbContext _context;

    public StudentsController(StudentDbContext context)
    {
        _context = context;
    }

   
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Student>>> GetAll()
    {
        try
        {
            var students = await _context.Students.ToListAsync();
            return Ok(students);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    
    [HttpGet("{id}")]
    public async Task<ActionResult<Student>> GetById(int id)
    {
        try
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
                return NotFound($"Student with Id {id} not found.");

            return Ok(student);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    
    [HttpPost]
    public async Task<ActionResult<Student>> Create([FromBody] Student student)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = student.Id }, student);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    
    [HttpPatch("{id}")]
    public async Task<IActionResult> Patch(int id, [FromBody] StudentPatchDto patchDto)
    {
        try
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
                return NotFound($"Student with Id {id} not found.");

            if (patchDto.FirstName != null)
                student.FirstName = patchDto.FirstName;

            if (patchDto.LastName != null)
                student.LastName = patchDto.LastName;

            if (patchDto.DateOfBirth.HasValue)
                student.DateOfBirth = patchDto.DateOfBirth.Value;

            if (patchDto.Score.HasValue)
                student.Score = patchDto.Score.Value;

            await _context.SaveChangesAsync();
            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }

    
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
                return NotFound($"Student with Id {id} not found.");

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal server error: {ex.Message}");
        }
    }
}