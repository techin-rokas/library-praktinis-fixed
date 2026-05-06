namespace Library.Services
{
    public interface ILoanService
    {
        List<Entities.Loan> GetAll();
        Entities.Loan Get(int id);
        int Borrow(int memberId, int bookId);
        void Return(int loanId);
        List<Entities.Loan> GetActive();
    List<Entities.Loan> GetByMember(int memberId);
    }
}