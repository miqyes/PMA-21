namespace RestApi.Models;

public sealed class StudentRequest
{
    public string? Name { get; set; }
    public double? Score { get; set; }
    public int? Age { get; set; }
}