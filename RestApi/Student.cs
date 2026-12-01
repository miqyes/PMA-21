using System;

namespace RestApi.Models;

public class Student
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";   
    public double Score { get; set; }
    public int Age { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}