using Application.Repositories;
using LumiaFoundation.Core.Domain.Exceptions;

namespace Application.Tarefas.Queries.GetTarefa
{
    public class GetTarefaQuery(IRepositoryManager repositoryManager) : IGetTarefaQuery
    {
        private readonly IRepositoryManager _repository = repositoryManager;

        public async Task<TarefaModel> ExecuteAsync(Guid categoriaId, Guid tarefaId)
        {
            var tarefa = await _repository.Tarefa.GetTarefaAsync(categoriaId, tarefaId, trackChanges: false)
                ?? throw new EntityNotFoundException("Tarefa não encontrada");

            return TarefaModel.FromDomain(tarefa);
        }
    }
}