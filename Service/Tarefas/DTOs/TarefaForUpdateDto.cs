using Application.Tarefas.Commands.UpdateTarefa;

namespace Service.Tarefas.DTOs;

public class TarefaForUpdateDto
{
    public string Descricao { get; set; } = string.Empty;
    public bool Finalizada { get; set; }

    public TarefaModelForUpdate ToModelForUpdate() => new()
    {
        Descricao = Descricao,
        Finalizada = Finalizada
    };
}