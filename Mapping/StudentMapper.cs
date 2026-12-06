using Riok.Mapperly.Abstractions;
using mapping.Dtos;
using mapping.Models;

namespace mapping.Mapping;

[Mapper]
public static partial class StudentMapper
{
    [MapperIgnoreTarget(nameof(Student.Id))]
    [MapperIgnoreTarget(nameof(Student.AverageGrade))]
    [MapperIgnoreTarget(nameof(Student.CreatedAt))]
    public static partial Student ToEntity(CreateStudentRequest request);

    public static partial StudentResponse ToResponse(Student student);
}