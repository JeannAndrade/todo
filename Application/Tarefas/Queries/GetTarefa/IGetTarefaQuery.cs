
namespace Application.Tarefas.Queries.GetTarefa
{
    public interface IGetTarefaQuery
    {
        Task<TarefaModel> ExecuteAsync(Guid categoriaId, Guid tarefaId);
    }
}
