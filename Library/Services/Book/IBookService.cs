using Library.Entities;
namespace Library.Services
{
    public class CreateBook
    {
        public string Title { get; set; }
        public string ISBN { get; set; }
        public int Year { get; set; }
        public int CountAvailable { get; set; }
        public int AuthorId { get; set; }
    }

    public interface IBookService
    {
        List<Entities.Book> GetAll();
        Entities.Book Get(int id);
        int Create(CreateBook model);
        void Delete(int id);
    }
}