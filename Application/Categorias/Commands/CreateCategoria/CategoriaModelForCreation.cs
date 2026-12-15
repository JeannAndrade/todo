using System.ComponentModel.DataAnnotations;
using Domain.Categorias;

namespace Application.Categorias.Commands.CreateCategoria;

public record CategoriaModelForCreation
{
    [Required(ErrorMessage = "Nome da Categoria é obrigatório")]
    [MaxLength(60, ErrorMessage = "Nome da Categoria não deve exceder 60 caracteres")]
    public string Nome { get; set; } = string.Empty;

    public Categoria ToDomain() => new()
    {
        Nome = Nome
    };
}
