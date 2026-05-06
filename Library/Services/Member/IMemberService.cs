namespace Library.Services
{
    public interface IMemberService
    {
        List<Entities.Member> GetAll();
        Entities.Member Get(int id);
        int Create(string name, string email);
        void Delete(int id);
    }
}