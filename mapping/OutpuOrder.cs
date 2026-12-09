using System.Xml.Serialization;

namespace Mapping;

[XmlRoot("OrderResponse")]
public class OutputOrder
{
    public int Id { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public double Price { get; set; }
    public double TotalPrice { get; set; }
    public DateTime CreatedAt { get; set; }

    public OutputOrder()
    {
    }
}