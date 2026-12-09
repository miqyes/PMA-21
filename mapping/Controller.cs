using Microsoft.AspNetCore.Mvc;

namespace Mapping;

[ApiController]
[Route("api/[controller]")]
[Produces("application/xml")]
public class OrderController : ControllerBase
{
    private readonly AplicationDb _context;

    public OrderController(AplicationDb context)
    {
        _context = context;
    }

    [HttpPost]
    [Consumes("application/json")]
    public IActionResult CreateOrder([FromBody] InputOrder Request)
    {
        DbOrder NewOrder = Mapper.ToDb(Request);
        _context.Orders.Add(NewOrder);
        _context.SaveChanges();

        OutputOrder OrderResulat = Mapper.ToOutput(NewOrder);
        return StatusCode(201, OrderResulat);
    }

    [HttpGet("{Id}")]
    public IActionResult GetOrderById(int Id)
    {
        DbOrder? FoundOrder = _context.Orders.Find(Id);

        if (FoundOrder == null)
        {
            return NotFound();
        }

        OutputOrder OrderResult = Mapper.ToOutput(FoundOrder);
        return Ok(OrderResult);
    }

    [HttpGet]
    public IActionResult GetAllOrders()
    {
        List<DbOrder> OrderList = _context.Orders.ToList();

        List<OutputOrder> OrderResult = new List<OutputOrder>();

        for (int i = 0; i < OrderList.Count; i++)
        {
            OutputOrder Order = Mapper.ToOutput(OrderList[i]);
            OrderResult.Add(Order);
        }

        return Ok(OrderResult);
    }
}