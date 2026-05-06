using Library.Services;
using Microsoft.AspNetCore.Mvc;

namespace Library.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;
        public BooksController(IBookService bookService) { _bookService = bookService; }

        [HttpGet]
        public IActionResult GetAll()
        => Ok(_bookService.GetAll());

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var book = _bookService.Get(id);
            if (book == null) return NotFound($"Book {id} not found.");
            return Ok(book);
        }

        [HttpPost]
        public IActionResult Create([FromBody] CreateBook model)
        {
            try { return Ok(new { id = _bookService.Create(model) }); }
            catch (ArgumentException ex) { return BadRequest(ex.Message); }
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id) { _bookService.Delete(id); return Ok(); }
    }
}