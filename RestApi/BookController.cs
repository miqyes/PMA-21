using Microsoft.AspNetCore.Mvc;

namespace restApi
{
    [ApiController]
    [Route("book")]
    public class BookController : ControllerBase
    {
        private readonly BookStorage storage;

        public BookController(BookStorage storage)
        {
            this.storage = storage;
        }

        // GET /book — всі книги
        [HttpGet]
        public IActionResult GetAllBooks()
        {
            return Ok(storage.Read());
        }

        // GET /book/1 — одна книга
        [HttpGet("{Id}")]
        public IActionResult GetBook([FromRoute] int Id)
        {
            if (Id <= 0)
                return BadRequest("Id must be greater than 0.");

            Book? currentBook = storage.GetById(Id);

            if (currentBook == null)
                return NotFound("Book with this ID not found");

            return Ok(currentBook);
        }

        // POST /book — створити нову книгу
        [HttpPost]
        public IActionResult CreateBook([FromBody] Book? newBook)
        {
            if (newBook == null)
                return BadRequest("Data is empty.");
            if (newBook.Id <= 0)
                return BadRequest("Id must be greater than 0.");
            if (newBook.Price < 0)
                return BadRequest("Price can`t be negative");
            if (storage.Exists(newBook.Id))
                return Conflict("Book with this Id already exists.");

            storage.Add(newBook);
            return Created($"/book/{newBook.Id}", newBook);
        }

        // PUT /book/1 — повністю замінити книгу (треба передати всі поля)
        [HttpPut("{Id}")]
        public IActionResult PutBook([FromRoute] int Id, [FromBody] Book? putData)
        {
            if (Id <= 0)
                return BadRequest("Id must be greater than 0.");
            if (putData == null)
                return BadRequest("Data for update is missing");
            if (string.IsNullOrWhiteSpace(putData.Title))
                return BadRequest("Title is required");
            if (string.IsNullOrWhiteSpace(putData.Author))
                return BadRequest("Author is required");
            if (putData.Price < 0)
                return BadRequest("Price can`t be negative");

            Book? existingBook = storage.GetById(Id);

            if (existingBook == null)
                return NotFound("Book with this Id not found.");

            // Id береться з адреси, а не з тіла запиту
            existingBook.Title = putData.Title;
            existingBook.Author = putData.Author;
            existingBook.Price = putData.Price;
            storage.Update(existingBook);

            return Ok(existingBook);
        }

        // PATCH /book/1 — змінити тільки ті поля, які передали
        [HttpPatch("{Id}")]
        public IActionResult PatchBook([FromRoute] int Id, [FromBody] BookPatch? patchData)
        {
            if (Id <= 0)
                return BadRequest("Id must be greater than 0.");
            if (patchData == null)
                return BadRequest("Data for update is missing");
            if (patchData.Price < 0)
                return BadRequest("Price can`t be negative");

            Book? existingBook = storage.GetById(Id);

            if (existingBook == null)
                return NotFound("Book with this Id not found.");

            if (patchData.Title != null)
                existingBook.Title = patchData.Title;
            if (patchData.Author != null)
                existingBook.Author = patchData.Author;
            if (patchData.Price != null)
                existingBook.Price = patchData.Price.Value;

            storage.Update(existingBook);

            return Ok(existingBook);
        }

        // DELETE /book/1 — видалити книгу
        [HttpDelete("{Id}")]
        public IActionResult DeleteBook([FromRoute] int Id)
        {
            if (Id <= 0)
                return BadRequest("Id must be greater than 0.");

            Book? bookToDelete = storage.GetById(Id);

            if (bookToDelete == null)
                return NotFound("Book with this ID not found");

            storage.Delete(Id);

            return Ok();
        }
    }
}