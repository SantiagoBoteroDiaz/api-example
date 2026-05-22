using crudapi.Models;
using Microsoft.EntityFrameworkCore;

namespace crudapi.Data;

public class PostgresDbcontext : DbContext
{
    public PostgresDbcontext(DbContextOptions<PostgresDbcontext> options) : base(options)
    {
        
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>()
            .Property(b => b.Fecha_creacion)
            .HasDefaultValueSql("NOW()")
            .ValueGeneratedOnAdd(); 
    }
    public DbSet<Book> Books { get; set; } 
}