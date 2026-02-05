    using Biblioteca.Infrastructure.Data;
    using Domain.Entities;
    using Microsoft.EntityFrameworkCore;

namespace Infrastructure
    {
        public class EstoqueRepository : iEstoqueRepository
        {
            private readonly AppDbContext _context;

            public EstoqueRepository(AppDbContext context)
            {
                _context = context;
            }

        public Task Adicionar(Estoque estoque)
        {
            throw new NotImplementedException();
        }

        public Task Apagar(Estoque estoque)
        {
            throw new NotImplementedException();
        }

        public Task Atualizar(Estoque estoque)
        {
            throw new NotImplementedException();
        }

        public Task ObterPorLivro(int idLivro)
        {
            throw new NotImplementedException();
        }
    }
    }

