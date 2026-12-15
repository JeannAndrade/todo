using Application.Categorias;

namespace Service.Categorias.DTOs;

public class CategoriaDto
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;

    public static CategoriaDto FromApplication(CategoriaModel categoria)
    {
        return new CategoriaDto
        {
            Id = categoria.Id,
            Nome = categoria.Nome
        };
    }

    public static List<CategoriaDto> FromApplication(List<CategoriaModel> categorias)
    {
        return [.. categorias.Select(FromApplication)];
    }
}
