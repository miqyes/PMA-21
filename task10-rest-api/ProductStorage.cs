using System.Text.Json;

namespace Task10RestApi;

public class ProductStorage
{
    private const string FilePath = "products.json";

    public List<Product> GetAll()
    {
        if (!File.Exists(FilePath))
            return new List<Product>();

        string json = File.ReadAllText(FilePath);
        if (string.IsNullOrWhiteSpace(json))
            return new List<Product>();

        try
        {
            List<Product> products = JsonSerializer.Deserialize<List<Product>>(json);
            if (products == null)
                return new List<Product>();
            return products;
        }
        catch (JsonException)
        {
            throw new InvalidOperationException($"File {FilePath} is damaged and cannot be read");
        }
    }

    public void SaveAll(List<Product> products)
    {
        JsonSerializerOptions options = new JsonSerializerOptions();
        options.WriteIndented = true;

        string json = JsonSerializer.Serialize(products, options);
        File.WriteAllText(FilePath, json);
    }
}
