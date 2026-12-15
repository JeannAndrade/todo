using System.ComponentModel.DataAnnotations;
using Domain.Tarefas;

namespace Application.Tarefas.Commands.CreateTarefa;

public record TarefaModelForCreation
{
    [Required(ErrorMessage = "Descrição da Tarefa é obrigatória")]
    [MaxLength(60, ErrorMessage = "Descrição da Tarefa não deve exceder 60 caracteres")]
    public string Descricao { get; set; } = string.Empty;

    [Required(ErrorMessage = "O status da Tarefa é obrigatório")]
    public bool Finalizada { get; set; }

    [Required(ErrorMessage = "A categoria da Tarefa é obrigatória")]
    public Guid CategoriaId { get; set; }


    public Tarefa ToDomain() => new()
    {
        Descricao = Descricao,
        Finalizada = Finalizada,
        CategoriaId = CategoriaId
    };
}