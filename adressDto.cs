namespace mapping.Dto;

public class AddressDto
{
    public string Country { get; set; } = "";
    public string City { get; set; } = "";
    public string Street { get; set; } = "";
    public int House { get; set; }
    public string PostalCode { get; set; } = "";
}