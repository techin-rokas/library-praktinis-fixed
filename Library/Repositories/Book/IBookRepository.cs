using Library.Entities;
namespace Library.Repositories
{
    public interface IBookRepository
    {
        List<Book> GetAll();
        Book Get(int id);
        int Create(Book book);
        void Update(Book book);
        void Delete(int id);
    }
}