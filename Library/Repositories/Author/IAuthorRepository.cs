using Library.Entities;
namespace Library.Repositories
{
    public interface IAuthorRepository
    {
        List<Author> GetAll();
        Author Get(int id);
        int Create(Author author);
        void Delete(int id);
    }
}