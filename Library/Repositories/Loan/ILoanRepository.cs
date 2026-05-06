using Library.Entities;
namespace Library.Repositories
{
    public interface ILoanRepository
    {
        List<Loan> GetAll();
        Loan Get(int id);
        int Create(Loan loan);
        List<Loan> GetByMember(int memberId);
        List<Loan> GetActive();
        void Update(Loan loan);
    }
}