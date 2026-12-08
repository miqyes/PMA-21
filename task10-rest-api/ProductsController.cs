using Microsoft.AspNetCore.Mvc;

namespace Task10RestApi;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly ProductStorage storage;

    public ProductsController(ProductStorage storage)
    {
        this.storage = storage;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(storage.GetAll());
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        Product product = FindProduct(storage.GetAll(), id);
        if (product == null)
            return NotFound($"Product with id {id} not found");

        return Ok(product);
    }

    [HttpPost]
    public IActionResult Create([FromBody] Product product)
    {
        string error = Validate(product.Name, product.Price, product.Quantity);
        if (error != null)
            return BadRequest(error);

        List<Product> products = storage.GetAll();
        product.Id = GetNextId(products);
        products.Add(product);
        storage.SaveAll(products);

        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    [HttpPatch("{id}")]
    public IActionResult Update(int id, [FromBody] ProductPatch patch)
    {
        List<Product> products = storage.GetAll();
        Product product = FindProduct(products, id);
        if (product == null)
            return NotFound($"Product with id {id} not found");

        string newName = product.Name;
        decimal newPrice = product.Price;
        int newQuantity = product.Quantity;

        if (patch.Name != null)
            newName = patch.Name;
        if (patch.Price != null)
            newPrice = patch.Price.Value;
        if (patch.Quantity != null)
            newQuantity = patch.Quantity.Value;

        string error = Validate(newName, newPrice, newQuantity);
        if (error != null)
            return BadRequest(error);

        product.Name = newName;
        product.Price = newPrice;
        product.Quantity = newQuantity;
        storage.SaveAll(products);

        return Ok(product);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        List<Product> products = storage.GetAll();
        Product product = FindProduct(products, id);
        if (product == null)
            return NotFound($"Product with id {id} not found");

        products.Remove(product);
        storage.SaveAll(products);

        return NoContent();
    }

    private static Product FindProduct(List<Product> products, int id)
    {
        foreach (Product product in products)
        {
            if (product.Id == id)
                return product;
        }
        return null;
    }

    private static int GetNextId(List<Product> products)
    {
        int maxId = 0;
        foreach (Product product in products)
        {
            if (product.Id > maxId)
                maxId = product.Id;
        }
        return maxId + 1;
    }

    private static string Validate(string name, decimal price, int quantity)
    {
        if (string.IsNullOrWhiteSpace(name))
            return "Name cannot be empty";
        if (price < 0)
            return "Price cannot be negative";
        if (quantity < 0)
            return "Quantity cannot be negative";
        return null;
    }
}
