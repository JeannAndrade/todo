using Domain.Tarefas;

namespace Application.Repositories;

public interface ITarefaRepository
{
    Task<IEnumerable<Tarefa>> GetTarefasAsync(Guid categoriaId, TarefaParameters tarefaParameters, bool trackChanges);
    Task<Tarefa?> GetTarefaAsync(Guid categoriaId, Guid id, bool trackChanges);
    void Create(Tarefa tarefa);
    void Update(Tarefa tarefa);
    void Delete(Tarefa tarefa);
}
