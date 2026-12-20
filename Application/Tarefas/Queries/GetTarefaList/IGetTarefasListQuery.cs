
using Application.Repositories;

namespace Application.Tarefas.Queries.GetTarefaList
{
    public interface IGetTarefasListQuery
    {
        Task<List<TarefaModel>> ExecuteAsync(Guid categoriaId, TarefaParameters parameters);
    }
}