
using Application.Repositories;
using LumiaFoundation.Core.Validators;

namespace Application.Tarefas.Commands.CreateTarefa;

public class CreateTarefaCommand(IRepositoryManager repositoryManager) : ICreateTarefaCommand
{
    private readonly IRepositoryManager _repositoryManager = repositoryManager;

    public async Task<TarefaModel> ExecuteAsync(TarefaModelForCreation tarefaModel)
    {
        CommandValidator.Validate(tarefaModel);

        var tarefa = tarefaModel.ToDomain();
        _repositoryManager.Tarefa.Create(tarefa);
        await _repositoryManager.SaveAsync();

        return TarefaModel.FromDomain(tarefa);
    }
}