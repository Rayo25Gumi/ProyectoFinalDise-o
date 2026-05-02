using Microsoft.EntityFrameworkCore;

namespace ProjecteMP09.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Pelicula> Peliculas { get; set; }
    }
}