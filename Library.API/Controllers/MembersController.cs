using Library.Services;
using Microsoft.AspNetCore.Mvc;

namespace Library.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MembersController : ControllerBase
    {
        private readonly IMemberService _memberService;
        public MembersController(IMemberService memberService) { _memberService = memberService; }

        [HttpGet]
        public IActionResult GetAll()
        => Ok(_memberService.GetAll());

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var member = _memberService.Get(id);
            if (member == null) return NotFound("Member not found.");
            return Ok(new { member.Id, member.Name, member.Email });
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterMemberRequest req)
        {
            try { return Ok(new { id = _memberService.Create(req.Name, req.Email) }); }
            catch (ArgumentException ex) { return BadRequest(ex.Message); }
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id) { _memberService.Delete(id); return Ok(); }
    }

    public class RegisterMemberRequest
    {
        public string Name { get; set; }
        public string Email { get; set; }

    }
}