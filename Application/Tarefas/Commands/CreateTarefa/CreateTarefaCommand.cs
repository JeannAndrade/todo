
using Application.Hashtags;
using Application.Repositories;
using LumiaFoundation.Core.Utils;
using LumiaFoundation.Core.Validators;

namespace Application.Tarefas.Commands.CreateTarefa;

public class CreateTarefaCommand(
    IRepositoryManager repositoryManager,
    IHashtagResolver hashtagResolver) : ICreateTarefaCommand
{
    private readonly IRepositoryManager _repositoryManager = repositoryManager;
    private readonly IHashtagResolver _hashtagResolver = hashtagResolver;

    public async Task<TarefaModel> ExecuteAsync(TarefaModelForCreation tarefaModel)
    {
        var descricaoTarefa = TextoHelper.ExtrairHashtags(tarefaModel.Descricao, out var hashtags);

        tarefaModel.Descricao = descricaoTarefa;

        CommandValidator.Validate(tarefaModel);

        var tarefa = tarefaModel.ToDomain();

        foreach (var hashtag in await _hashtagResolver.ResolveAsync(hashtags))
            tarefa.Hashtags.Add(hashtag);

        _repositoryManager.Tarefa.Create(tarefa);
        await _repositoryManager.SaveAsync();

        return TarefaModel.FromDomain(tarefa);
    }
}