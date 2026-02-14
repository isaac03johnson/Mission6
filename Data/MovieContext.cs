using Microsoft.EntityFrameworkCore;
using Mission6.Models;

namespace Mission6.Data
{
    public class MovieContext : DbContext
    {
        public MovieContext(DbContextOptions<MovieContext> options) : base(options) { }
        public DbSet<Movie> Movies { get; set; }
    }
}

