namespace Domain.Entities;

public class Livro
{
    public Guid Id { get; private set; }
    public string Titulo { get; private set; }
    public string Autor { get; private set; }
    public virtual Estoque Estoque {get; set;}
    public virtual List<Emprestimo> Emprestimo { get; set;}

    public Livro(string titulo, string autor)
    {
        Id = Guid.NewGuid();
        Titulo = titulo;
        Autor = autor;
        Estoque = new Estoque();
        Emprestimo = new List<Emprestimo>();
    }

    public bool PodeCadastrar()
    {
        if (Estoque.Quantidade <= 0)
            return false;
        if (string.IsNullOrEmpty(Titulo))
            return false;

        return true;
    }


    public void Emprestar()
    {


        if (!Estoque.Disponivel)
            throw new InvalidOperationException("Livro indisponível.");

        Estoque.Quantidade--;
        if (Estoque.Quantidade <= 0)
            Estoque.Disponivel = false;
        else
            Estoque.Disponivel = true;

    }

    public void Devolver()
    {
        Estoque.Quantidade++;

        if (Estoque.Quantidade > 0)
            Estoque.Disponivel = true;


    }
}
