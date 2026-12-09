namespace Mapping;

public static class Mapper
{
    public static DbOrder ToDb(InputOrder Request)
    {
        DbOrder Order = new DbOrder();
        Order.ProductName = Request.ProductName;
        Order.Quantity = Request.Quantity;
        Order.Price = Request.Price;
        Order.TotalPrice = Request.Quantity * Request.Price;
        Order.CreatedAt = DateTime.UtcNow;
        return Order;
    }
    public static OutputOrder ToOutput(DbOrder Order)
    {
        OutputOrder OrderResult = new OutputOrder();
        OrderResult.Id = Order.Id;
        OrderResult.ProductName = Order.ProductName;
        OrderResult.Quantity = Order.Quantity;
        OrderResult.Price = Order.Price;
        OrderResult.TotalPrice = Order.TotalPrice;
        OrderResult.CreatedAt = Order.CreatedAt;
        return OrderResult;
    }
}