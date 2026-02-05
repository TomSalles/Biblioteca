using Domain.Entities;
using Microsoft.EntityFrameworkCore;


namespace Biblioteca.Infrastructure.Data
{

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }


        public DbSet<Livro> Livros { get; set; }
        public DbSet<Emprestimo> Emprestimos { get; set; }
        public DbSet<Estoque> Estoques { get; set; }

    }
}
