
using Application.Repositories;

namespace Application.Tarefas.Queries.GetTaferaList
{
    public interface IGetTarefasListQuery
    {
        Task<List<TarefaModel>> ExecuteAsync(Guid categoriaId, TarefaParameters parameters);
    }
}