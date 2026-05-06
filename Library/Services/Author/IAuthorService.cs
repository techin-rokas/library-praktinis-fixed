using Library.Entities;
namespace Library.Services
{
    public class CreateAuthor
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }

    public interface IAuthorService
    {
        List<Author> GetAll();
        Author Get(int id);
        int Create(CreateAuthor model);
        void Delete(int id);
    }
}