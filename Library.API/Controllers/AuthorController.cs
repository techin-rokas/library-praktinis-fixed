using Library.Services;
using Microsoft.AspNetCore.Mvc;

namespace Library.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthorController : ControllerBase
    {
        private readonly IAuthorService _authorService;
        public AuthorController(IAuthorService authorService) { _authorService = authorService; }

        [HttpGet]
        public IActionResult GetAll()
        => Ok(_authorService.GetAll());

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var author = _authorService.Get(id);
            if (author == null) return NotFound($"Author {id} not found.");
            return Ok(author);
        }

        [HttpPost]
        public IActionResult Create([FromBody] CreateAuthor model)
        {
            try { return Ok(new { id = _authorService.Create(model) }); }
            catch (ArgumentException ex) { return BadRequest(ex.Message); }
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id) { _authorService.Delete(id); return Ok(); }
    }
}