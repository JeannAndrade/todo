using Domain.Tarefas;
using LumiaFoundation.Core.Domain;

namespace Domain.Categorias;

public class Categoria : Entity
{
    public string Nome { get; set; } = string.Empty;

    public ICollection<Tarefa> Tarefas { get; set; } = [];
}