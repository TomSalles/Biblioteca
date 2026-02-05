namespace Domain.Entities
{
    public interface iEstoqueRepository
    {
        Task ObterPorLivro(int idLivro);
        Task Adicionar(Estoque estoque);
        Task Atualizar(Estoque estoque);
        Task Apagar(Estoque estoque);

    }
}
