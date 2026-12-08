namespace Task10RestApi;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }
}

public class ProductPatch
{
    public string Name { get; set; }
    public decimal? Price { get; set; }
    public int? Quantity { get; set; }
}
