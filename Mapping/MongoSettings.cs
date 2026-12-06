namespace mapping.Settings;

public class MongoSettings
{
    public string ConnectionString { get; set; } = string.Empty;
    public string Database { get; set; } = string.Empty;
    public string StudentsCollection { get; set; } = "students";
}