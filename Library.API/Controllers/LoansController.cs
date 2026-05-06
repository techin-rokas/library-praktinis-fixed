using Library.Services;
using Microsoft.AspNetCore.Mvc;

namespace Library.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoansController : ControllerBase
    {
        private readonly ILoanService _loanService;
        public LoansController(ILoanService loanService) { _loanService = loanService; }

        [HttpGet]
        public IActionResult GetAll()
        => Ok(_loanService.GetAll());

        [HttpGet("active")]
        public IActionResult GetActive()
        => Ok(_loanService.GetActive());

        [HttpGet("member/{memberId}")]
        public IActionResult GetByMember(int memberId)
        => Ok(_loanService.GetByMember(memberId));

        [HttpPost("borrow")]
        public IActionResult Borrow([FromBody] BorrowRequest req)
        {
            try { return Ok(new { id = _loanService.Borrow(req.MemberId, req.BookId) }); }
            catch (ArgumentException ex) { return BadRequest(ex.Message); }
        }

        [HttpPut("{loanId}/return")]
        public IActionResult Return(int loanId)
        {
            try { _loanService.Return(loanId); return Ok(); }
            catch (ArgumentException ex) { return BadRequest(ex.Message); }
        }
    }

    public class BorrowRequest
    {
        public int MemberId { get; set; }
        public int BookId { get; set; }
    }
}