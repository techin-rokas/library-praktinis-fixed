using Library.Data;
using Library.Entities;
using Microsoft.EntityFrameworkCore;

namespace Library.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly LibraryDbContext _context;
        public BookRepository(LibraryDbContext _context)
        {
            this._context = _context;
        }

        public List<Entities.Book> GetAll()
            => _context.Books.Include(b => b.Author).ToList();
        public Entities.Book Get(int id)
            => _context.Books.Include(b => b.Author)
            .FirstOrDefault(b => b.Id == id);

        public int Create(Entities.Book book)
        {
            _context.Books.Add(book);
            _context.SaveChanges();
            return book.Id;
        }

        public void Update(Entities.Book book)
        {
            _context.Books.Update(book);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            Entities.Book book = _context.Books.Find(id);
            if (book == null) return;
            _context.Books.Remove(book);
            _context.SaveChanges();
        }
    }
}