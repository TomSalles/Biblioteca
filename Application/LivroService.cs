using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application
{
    public class LivroService
    {
        private readonly ILivroRepository _repository;

        public LivroService(ILivroRepository repository)
        {
            _repository = repository;
        }

        public async Task Cadastrar(string titulo, string autor)
        {
            var livro = new Livro(titulo, autor);
            await _repository.AddAsync(livro);
        }

        public async Task<IEnumerable<Livro>> Listar()
        {
            return await _repository.GetAllAsync();
        }
    }
}
