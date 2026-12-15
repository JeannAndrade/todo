using Domain.Categorias;

namespace Application.Categorias;

public record CategoriaModel
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;

    public static CategoriaModel FromDomain(Categoria categoria)
    {
        return new CategoriaModel
        {
            Id = categoria.Id,
            Nome = categoria.Nome
        };
    }
}
