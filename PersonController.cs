using Microsoft.AspNetCore.Mvc;
using mapping.Dto;
using mapping.Mapping;
using mapping.Models;

namespace mapping.Controllers;

[ApiController]
[Route("[controller]")]
[Produces("application/xml")]
public class PersonController : ControllerBase
{
    [HttpPost]
    public ActionResult<Person> Post(SubjectDto dto)
    {
        if (dto.FirstName == "")
        {
            return BadRequest("Name is empty");
        }
        if (dto.SecondName == "")
        {
            return BadRequest("Name is empty");
        }
       
        Person person = PersonMapper.ToPerson(dto);
        
        return person;
    }
}