using Library.Data;
using Library.Entities;
using Microsoft.EntityFrameworkCore;

namespace Library.Repositories
{
    public class LoanRepository : ILoanRepository
    {
        private readonly LibraryDbContext _context;
        public LoanRepository(LibraryDbContext _context)
        {
            this._context = _context;
        }

        public List<Entities.Loan> GetAll()
            => _context.Loans.Include(l => l.Book).Include(l => l.Member).ToList();

        public Entities.Loan Get(int id)
            => _context.Loans.Include(l => l.Book).Include(l => l.Member)
            .FirstOrDefault(l => l.Id == id);

        public int Create(Entities.Loan loan)
        {
            _context.Loans.Add(loan);
            _context.SaveChanges();
            return loan.Id;
        }

        public List<Entities.Loan> GetByMember(int memberId)
            => _context.Loans.Include(l => l.Book)
            .Where(l => l.MemberId == memberId).ToList();

        public List<Entities.Loan> GetActive()
            => _context.Loans.Include(l => l.Book).Include(l => l.Member)
            .Where(l => l.IsReturned == false).ToList();

        public void Update(Entities.Loan loan)
        {
            _context.Loans.Update(loan);
            _context.SaveChanges();
        }
    }
}