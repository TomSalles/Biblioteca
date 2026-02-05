using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public interface ILivroRepository
    {
        Task<Livro> ObterPorId(int id);
        Task Adicionar(Livro livro);
        Task Atualizar(Livro livro);
        Task<IEnumerable<Livro>> GetAllAsync();
        Task Apagar(Livro livro);

    }
}
