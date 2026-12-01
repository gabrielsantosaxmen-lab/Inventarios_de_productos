using Microsoft.EntityFrameworkCore;

namespace InventarioProductos
{
    public class AppDbContext : DbContext
    {
        public DbSet<Productos> Productos { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=InventarioProductosDB;Trusted_Connection=True;");
        }
    }
}
