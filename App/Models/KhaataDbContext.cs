using Microsoft.EntityFrameworkCore;

namespace App.Models
{
    public class KhaataDbContext:DbContext
    {

        public KhaataDbContext(DbContextOptions<KhaataDbContext> options): base(options)
        {

        }

        public DbSet<User> Users { get; set; }
        public DbSet<MajorTransaction> MajorTransactions { get; set; }
        public DbSet<UserTransaction> UserTransactions { get; set; }

    }
}
