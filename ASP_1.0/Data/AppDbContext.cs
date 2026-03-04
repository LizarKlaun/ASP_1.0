using ASP_1._0.Models;
using Microsoft.EntityFrameworkCore;

namespace ASP_1._0.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options)
        {

        }

        public DbSet<Note> Notes => Set<Note>();

        protected AppDbContext()
        {

        }
    }
}
