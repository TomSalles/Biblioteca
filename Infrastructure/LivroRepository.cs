using Biblioteca.Infrastructure.Data;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure
{
    public class LivroRepository : ILivroRepository
    {
        private readonly AppDbContext _context;

        public LivroRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Livro livro)
        {
            _context.Livros.Add(livro);
            await _context.SaveChangesAsync();
        }

        public Task Adicionar(Livro livro)
        {
            throw new NotImplementedException();
        }

        public Task Atualizar(Livro livro)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Livro>> GetAllAsync()
        {
            return await _context.Livros.ToListAsync();
        }

        public Task<Livro> ObterPorId(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<Livro> Apagar(Livro livro)
        {
            throw new NotImplementedException();
        }
    }

}
