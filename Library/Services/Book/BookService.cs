using Library.Repositories;

namespace Library.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;
        public BookService(IBookRepository bookRepository) { _bookRepository = bookRepository; }

        public List<Entities.Book> GetAll() => _bookRepository.GetAll();
        public Entities.Book Get(int id) => _bookRepository.Get(id);
        public void Delete(int id) => _bookRepository.Delete(id);

        public int Create(CreateBook model)
        {
            if (string.IsNullOrWhiteSpace(model.Title))
                throw new ArgumentException("Title is required.");
            if (model.CountAvailable < 0)
                throw new ArgumentException("CountAvailable cannot be negative.");

            Entities.Book book = new()
            {
                Title = model.Title,
                ISBN = model.ISBN,
                Year = model.Year,
                CountAvailable = model.CountAvailable,
                AuthorId = model.AuthorId
            };
            return _bookRepository.Create(book);
        }
    }
}