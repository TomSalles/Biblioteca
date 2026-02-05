namespace Domain.Entities
{
    public interface iEmprestimoRepository
    {
        Task<Emprestimo> ObterPorId(int id);
        Task<Emprestimo> ObterPorLivro(int id);
        Task Adicionar(Emprestimo emprestimo);
        Task Atualizar(Emprestimo emprestimo);
        Task<IEnumerable<Emprestimo>> GetAllAsync();
        Task Apagar(Emprestimo emprestimo);

    }
}
