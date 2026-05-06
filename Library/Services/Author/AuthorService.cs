using System.Security.Cryptography;
using System.Text;
using Library.Repositories;

namespace Library.Services
{
    public class AuthorService : IAuthorService
    {
        private readonly IAuthorRepository _authorRepository;
        public AuthorService(IAuthorRepository authorRepository) { _authorRepository = authorRepository; }

        public List<Entities.Author> GetAll() => _authorRepository.GetAll();
        public Entities.Author Get(int id) => _authorRepository.Get(id);
        public void Delete(int id) => _authorRepository.Delete(id);

        public int Create(CreateAuthor model)
        {
            if (string.IsNullOrWhiteSpace(model.FirstName))
                throw new ArgumentException("FirstName is required.");
            if (string.IsNullOrWhiteSpace(model.LastName))
                throw new ArgumentException("LastName is required.");

            Entities.Author author = new()
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
            };
            return _authorRepository.Create(author);
        }
    }
}