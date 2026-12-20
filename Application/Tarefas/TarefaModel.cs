using Domain.Tarefas;

namespace Application.Tarefas;

public record TarefaModel
{
  public Guid Id { get; set; }
  public string Descricao { get; set; } = string.Empty;
  public bool Finalizada { get; set; }
  public Guid CategoriaId { get; set; }
  public List<string> Hashtags { get; set; } = [];

  public static TarefaModel FromDomain(Tarefa tarefa)
  {
    return new TarefaModel
    {
      Id = tarefa.Id,
      Descricao = tarefa.Descricao,
      Finalizada = tarefa.Finalizada,
      CategoriaId = tarefa.CategoriaId,
      Hashtags = [.. tarefa.Hashtags.Select(h => h.Nome)]
    };
  }
}