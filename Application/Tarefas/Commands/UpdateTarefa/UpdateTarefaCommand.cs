using Application.Hashtags;
using Application.Repositories;
using LumiaFoundation.Core.Domain.Exceptions;
using LumiaFoundation.Core.Utils;
using LumiaFoundation.Core.Validators;

namespace Application.Tarefas.Commands.UpdateTarefa;

public class UpdateTarefaCommand(
    IRepositoryManager repositoryManager,
    IHashtagResolver hashtagResolver) : IUpdateTarefaCommand
{
    private readonly IRepositoryManager _repositoryManager = repositoryManager;
    private readonly IHashtagResolver _hashtagResolver = hashtagResolver;

    public async Task<TarefaModel> ExecuteAsync(TarefaModelForUpdate tarefaModel, Guid CategoriaId, Guid tarefaId)
    {
        var tarefa = await _repositoryManager.Tarefa.GetTarefaAsync(CategoriaId, tarefaId, trackChanges: true)
            ?? throw new EntityNotFoundException("Tarefa não encontrada");

        var descricaoTarefa = TextoHelper.ExtrairHashtags(tarefaModel.Descricao, out var hashtags);
        tarefaModel.Descricao = descricaoTarefa;

        CommandValidator.Validate(tarefaModel);

        tarefa.Descricao = tarefaModel.Descricao;
        tarefa.Finalizada = tarefaModel.Finalizada;
        var hashtagsResolvidas = await _hashtagResolver.ResolveAsync(hashtags);
        tarefa.Hashtags = [.. hashtagsResolvidas];

        _repositoryManager.Tarefa.Update(tarefa);
        await _repositoryManager.SaveAsync();

        return TarefaModel.FromDomain(tarefa);
    }
}
