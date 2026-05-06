using Library.Entities;
namespace Library.Repositories
{
    public interface IMemberRepository
    {
        List<Member> GetAll();
        Member Get(int id);
        int Create(Member member);
        void Delete(int id);
    }
}