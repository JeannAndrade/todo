using Application.Repositories;

namespace Application.Tarefas.Queries.GetTaferaList
{
    public class GetTarefasListQuery(IRepositoryManager repository) : IGetTarefasListQuery
    {
        private readonly IRepositoryManager _repository = repository;

        public async Task<List<TarefaModel>> ExecuteAsync(Guid categoriaId, TarefaParameters parameters)
        {
            var tarefas = await _repository.Tarefa.GetTarefasAsync(categoriaId, parameters, trackChanges: false);

            return [.. tarefas.Select(TarefaModel.FromDomain)];
        }
    }
}