namespace WebApplic.Context;
using Microsoft.EntityFrameworkCore;
using WebApplic.Classes;

public class StudentDb : DbContext
{
    public DbSet<Student> Students { get; set; }
    
    public StudentDb(DbContextOptions<StudentDb> options) : base(options)
    {
        Database.EnsureCreated();
    }
}
