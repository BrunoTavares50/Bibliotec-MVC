

using Bibliotec_MVC.Models;
using Microsoft.EntityFrameworkCore;

namespace Bibliotec_MVC.Contexts
{
    public class BdDbContext : DbContext
    {
        public BdDbContext(DbContextOptions<BdDbContext> options) : base(options){}
        public DbSet<Usuario> Usuario { get; set; } = null!;
        public DbSet<Categoria> Categoria { get; set; } = null!;
        public DbSet<Livro> Livro { get; set; } = null!;
        public DbSet<LivroCategoria> LivroCategoria { get; set; } = null!;
        public DbSet<Reserva> Reserva { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<LivroCategoria>().HasKey(lc => new {lc.LivroId, lc.CategoriaId});
        }
    }
}