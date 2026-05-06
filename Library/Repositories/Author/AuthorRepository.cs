using Library.Data;
using Library.Entities;
using Microsoft.EntityFrameworkCore;

namespace Library.Repositories
{
    public class AuthorRepository : IAuthorRepository
    {
        private readonly LibraryDbContext _context;
        public AuthorRepository(LibraryDbContext _context)
        {
            this._context = _context;
        }

        public List<Entities.Author> GetAll()
            => _context.Authors.Include(a => a.Books).ToList();
        public Entities.Author Get(int id) => _context.Authors.Include(a => a.Books)
            .FirstOrDefault(a => a.Id == id);

        public int Create(Entities.Author author)
        {
            _context.Authors.Add(author);
            _context.SaveChanges();
            return author.Id;
        }

        public void Update(Entities.Author author)
        {
            _context.Authors.Update(author);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            Entities.Author author = _context.Authors.Find(id);
            if (author == null) return;
            _context.Authors.Remove(author);
            _context.SaveChanges();
        }
    }
}