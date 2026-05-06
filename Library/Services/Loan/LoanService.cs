using Library.Repositories;

namespace Library.Services
{
    public class LoanService : ILoanService
    {
        private readonly ILoanRepository _loanRepository;
        private readonly IBookRepository _bookRepository;

        public LoanService(ILoanRepository loanRepository, IBookRepository bookRepository)
        {
            _loanRepository = loanRepository;
            _bookRepository = bookRepository;
        }

        public List<Entities.Loan> GetAll() => _loanRepository.GetAll();
        public Entities.Loan Get(int id) => _loanRepository.Get(id);
        public List<Entities.Loan> GetByMember(int memberId) => _loanRepository.GetByMember(memberId);
        public List<Entities.Loan> GetActive() => _loanRepository.GetActive();

        public int Borrow(int memberId, int bookId)
        {
            Entities.Book book = _bookRepository.Get(bookId);
            if (book == null)
                throw new ArgumentException("Book not found.");
            if (book.CountAvailable <= 0)
                throw new ArgumentException("No copies available.");

            book.CountAvailable--;
            _bookRepository.Update(book);

            Entities.Loan loan = new()
            {
                MemberId = memberId,
                BookId = bookId,
                LoanDate = DateTime.Now,
                IsReturned = false
            };
            return _loanRepository.Create(loan);
        }

        public void Return(int loanId)
        {
            Entities.Loan loan = _loanRepository.Get(loanId);
            if (loan == null)
                throw new ArgumentException("Loan not found.");
            if (loan.IsReturned)
                throw new ArgumentException("Already returned.");

            loan.IsReturned = true;
            loan.ReturnDate = DateTime.Now;
            _loanRepository.Update(loan);

            Entities.Book book = _bookRepository.Get(loan.BookId);
            book.CountAvailable++;
            _bookRepository.Update(book);
        }
    }
}