using Biblioteca.Infrastructure.Data;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure
{
    public class EmprestimoRepository : iEmprestimoRepository
    {
        private readonly AppDbContext _context;

        public EmprestimoRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task Adicionar(Emprestimo emprestimo)
        {
            throw new NotImplementedException();
        }

        public Task Apagar(Emprestimo emprestimo)
        {
            throw new NotImplementedException();
        }

        public Task Atualizar(Emprestimo emprestimo)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<Emprestimo>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<Emprestimo> ObterPorId(int id)
        {
            throw new NotImplementedException();
        }

        public Task<Emprestimo> ObterPorLivro(int id)
        {
            throw new NotImplementedException();
        }
    }
}
