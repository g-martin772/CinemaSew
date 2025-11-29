using Cinema.Model.Entities;
using Microsoft.EntityFrameworkCore;

namespace Cinema.Model;

public class MovieContext(DbContextOptions<MovieContext> options) : DbContext(options)
{
    public DbSet<Movie> Movies { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MovieContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}