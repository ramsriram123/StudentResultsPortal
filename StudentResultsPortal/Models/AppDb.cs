using Microsoft.EntityFrameworkCore;

namespace StudentResultsPortal.Models
{
    public class AppDb : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Data Source=RAMM;
                  Initial Catalog=StudentResultsPortal;
                  Integrated Security=True;
                  TrustServerCertificate=True");
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Result> Result { get; set; }
        public DbSet<User> Users { get; set; }
    }
}
