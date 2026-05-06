using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Library.Data
{
    public class LibraryDbContextFactory : IDesignTimeDbContextFactory<LibraryDbContext>
    {
        public LibraryDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<LibraryDbContext>();
            string conn = "Server=127.0.0.1;Port=3306;Database=library;Uid=root;Pwd=root;";
            optionsBuilder.UseMySql(conn, ServerVersion.AutoDetect(conn));
            return new LibraryDbContext(optionsBuilder.Options);
        }
    }
}