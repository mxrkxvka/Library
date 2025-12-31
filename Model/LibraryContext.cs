using Microsoft.EntityFrameworkCore;
using Library.Model;

namespace Library.Model
{
    public class LibraryContext: DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Status> Statuses { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=THECOMING\SQLEXPRESS;Database=Library;Trusted_Connection=True;MultipleActiveResultSets=true;");
        }
    }
}
