using Application.Tarefas.Commands.CreateTarefa;

namespace Service.Tarefas.DTOs;

public record TarefaForCreationDto(string Descricao, bool Finalizada)
{
    public TarefaModelForCreation ToModelForCreation(Guid CategoriaId) => new()
    {
        Descricao = Descricao,
        Finalizada = Finalizada,
        CategoriaId = CategoriaId
    };
}
