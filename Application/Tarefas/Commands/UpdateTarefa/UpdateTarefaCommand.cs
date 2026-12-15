using Application.Repositories;
using LumiaFoundation.Core.Domain.Exceptions;
using LumiaFoundation.Core.Validators;

namespace Application.Tarefas.Commands.UpdateTarefa
{
    public class UpdateTarefaCommand(IRepositoryManager repositoryManager) : IUpdateTarefaCommand
    {
        private readonly IRepositoryManager _repositoryManager = repositoryManager;

        public async Task<TarefaModel> ExecuteAsync(TarefaModelForUpdate tarefaModel, Guid CategoriaId, Guid tarefaId)
        {
            CommandValidator.Validate(tarefaModel);

            var tarefa = await _repositoryManager.Tarefa.GetTarefaAsync(CategoriaId, tarefaId, trackChanges: true)
            ?? throw new EntityNotFoundException("Tarefa não encontrada");

            tarefa.Descricao = tarefaModel.Descricao;
            tarefa.Finalizada = tarefaModel.Finalizada;

            _repositoryManager.Tarefa.Update(tarefa);
            await _repositoryManager.SaveAsync();

            return TarefaModel.FromDomain(tarefa);
        }
    }
}