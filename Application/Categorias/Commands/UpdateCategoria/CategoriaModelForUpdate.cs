using System.ComponentModel.DataAnnotations;

namespace Application.Categorias.Commands.UpdateCategoria;

public record CategoriaModelForUpdate
{
    [Required(ErrorMessage = "Nome da Categoria é obrigatório")]
    [MaxLength(60, ErrorMessage = "Nome da Categoria não deve exceder 60 caracteres")]
    public string Nome { get; set; } = string.Empty;
}
