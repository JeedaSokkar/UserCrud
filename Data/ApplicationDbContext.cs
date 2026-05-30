using Microsoft.EntityFrameworkCore;
using UserCrud.Models;

namespace UserCrud.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=UsersCrudDb;Trusted_Connection=True;");

        }
    }
}
