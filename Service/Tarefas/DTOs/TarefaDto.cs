using Application.Tarefas;

namespace Service.Tarefas.DTOs;

public class TarefaDto
{
    public Guid Id { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public bool Finalizada { get; set; }
    public List<string> Hashtags { get; set; } = [];

    public static TarefaDto FromApplication(TarefaModel tarefa)
    {
        return new TarefaDto
        {
            Id = tarefa.Id,
            Descricao = tarefa.Descricao,
            Finalizada = tarefa.Finalizada,
            Hashtags = tarefa.Hashtags
        };
    }

    public static List<TarefaDto> FromApplication(List<TarefaModel> tarefas)
    {
        return [.. tarefas.Select(FromApplication)];
    }
}