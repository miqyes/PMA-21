namespace Mapping;
public class DbOrder
{
    public int Id { get; set; }
    public string ProductName { get; set; }
    public int Quantity { get; set; }
    public double Price { get; set; }
    public double TotalPrice { get; set; }
    public DateTime CreatedAt { get; set; }
}