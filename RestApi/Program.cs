

using Npgsql;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string not found");

var app = builder.Build();


await using (var connection = new NpgsqlConnection(connectionString))
{
    await connection.OpenAsync();

    var createTableQuery = @"
        CREATE TABLE IF NOT EXISTS students
        (
            id SERIAL PRIMARY KEY,
            name VARCHAR(100) NOT NULL,
            age INTEGER NOT NULL,
            ""group"" VARCHAR(50) NOT NULL
        );
    ";

    await using var command = new NpgsqlCommand(createTableQuery, connection);
    await command.ExecuteNonQueryAsync();
}


app.MapGet("/students", async () =>
{
    var students = new List<Student>();

    await using var connection = new NpgsqlConnection(connectionString);
    await connection.OpenAsync();

    await using var command = new NpgsqlCommand(
        @"SELECT id, name, age, ""group"" FROM students", connection);

    await using var reader = await command.ExecuteReaderAsync();

    while (await reader.ReadAsync())
    {
        students.Add(new Student(
            reader.GetInt32(0),
            reader.GetString(1),
            reader.GetInt32(2),
            reader.GetString(3)
        ));
    }

    return Results.Ok(students);
});


app.MapGet("/students/{id:int}", async (int id) =>
{
    await using var connection = new NpgsqlConnection(connectionString);
    await connection.OpenAsync();

    var query = @"SELECT id, name, age, ""group""
                  FROM students WHERE id = @id";

    await using var command = new NpgsqlCommand(query, connection);
    command.Parameters.AddWithValue("id", id);

    await using var reader = await command.ExecuteReaderAsync();

    if (await reader.ReadAsync())
    {
        var student = new Student(
            reader.GetInt32(0),
            reader.GetString(1),
            reader.GetInt32(2),
            reader.GetString(3)
        );

        return Results.Ok(student);
    }

    return Results.NotFound(new { Message = "Студента не знайдено" });
});


app.MapPost("/students", async (CreateStudentDto dto) =>
{
    await using var connection = new NpgsqlConnection(connectionString);
    await connection.OpenAsync();

    var query = @"
        INSERT INTO students (name, age, ""group"")
        VALUES (@name, @age, @group)
        RETURNING id, name, age, ""group"";
    ";

    await using var command = new NpgsqlCommand(query, connection);

    command.Parameters.AddWithValue("name", dto.Name);
    command.Parameters.AddWithValue("age", dto.Age);
    command.Parameters.AddWithValue("group", dto.Group);

    await using var reader = await command.ExecuteReaderAsync();

    if (await reader.ReadAsync())
    {
        var student = new Student(
            reader.GetInt32(0),
            reader.GetString(1),
            reader.GetInt32(2),
            reader.GetString(3)
        );

        return Results.Created($"/students/{student.Id}", student);
    }

    return Results.BadRequest();
});


app.MapPatch("/students/{id:int}", async (int id, UpdateStudentDto dto) =>
{
    await using var connection = new NpgsqlConnection(connectionString);
    await connection.OpenAsync();

    var query = @"
        UPDATE students
        SET name = COALESCE(@name, name),
            age = COALESCE(@age, age),
            ""group"" = COALESCE(@group, ""group"")
        WHERE id = @id
        RETURNING id, name, age, ""group"";
    ";

    await using var command = new NpgsqlCommand(query, connection);

    command.Parameters.AddWithValue("id", id);
    command.Parameters.AddWithValue("name", (object?)dto.Name ?? DBNull.Value);
    command.Parameters.AddWithValue("age", (object?)dto.Age ?? DBNull.Value);
    command.Parameters.AddWithValue("group", (object?)dto.Group ?? DBNull.Value);

    await using var reader = await command.ExecuteReaderAsync();

    if (await reader.ReadAsync())
    {
        var updatedStudent = new Student(
            reader.GetInt32(0),
            reader.GetString(1),
            reader.GetInt32(2),
            reader.GetString(3)
        );

        return Results.Ok(updatedStudent);
    }

    return Results.NotFound(new { Message = "Студента для оновлення не знайдено" });
});


app.MapDelete("/students/{id:int}", async (int id) =>
{
    await using var connection = new NpgsqlConnection(connectionString);
    await connection.OpenAsync();

    var command = new NpgsqlCommand(
        "DELETE FROM students WHERE id = @id", connection);

    command.Parameters.AddWithValue("id", id);

    var rowsAffected = await command.ExecuteNonQueryAsync();

    if (rowsAffected > 0)
    {
        return Results.NoContent();
    }

    return Results.NotFound(new { Message = "Студента для видалення не знайдено" });
});

app.Run();


record Student(
    int Id,
    string Name,
    int Age,
    string Group);

record CreateStudentDto(
    string Name,
    int Age,
    string Group);

record UpdateStudentDto(
    string? Name,
    int? Age,
    string? Group);
