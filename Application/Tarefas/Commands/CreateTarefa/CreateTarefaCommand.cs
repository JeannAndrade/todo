
using Application.Repositories;
using Domain.Hashtags;
using Domain.Tarefas;
using LumiaFoundation.Core.Utils;
using LumiaFoundation.Core.Validators;

namespace Application.Tarefas.Commands.CreateTarefa;

public class CreateTarefaCommand(IRepositoryManager repositoryManager) : ICreateTarefaCommand
{
    private readonly IRepositoryManager _repositoryManager = repositoryManager;

    public async Task<TarefaModel> ExecuteAsync(TarefaModelForCreation tarefaModel)
    {
        var descricaoTarefa = TextoHelper.ExtrairHashtags(tarefaModel.Descricao, out var hashtags);

        tarefaModel.Descricao = descricaoTarefa;

        CommandValidator.Validate(tarefaModel);

        var tarefa = tarefaModel.ToDomain();

        await HandleHashtags(tarefa, hashtags);

        _repositoryManager.Tarefa.Create(tarefa);
        await _repositoryManager.SaveAsync();

        return TarefaModel.FromDomain(tarefa);
    }

    private async Task HandleHashtags(Tarefa tarefa, string[] hashtags)
    {
        foreach (var hashtag in hashtags)
        {
            var existingTag = await _repositoryManager.Hashtag.GetHashtagByNomeNormalizadoAsync(
                TextoHelper.Normalizar(hashtag), true);
            if (existingTag != null)
            {
                tarefa.Hashtags.Add(existingTag);
            }
            else
            {
                var newHashtag = new Hashtag
                {
                    Nome = hashtag,
                    NomeNormalizado =
                        TextoHelper.Normalizar(hashtag)
                };
                tarefa.Hashtags.Add(newHashtag);
            }
        }
    }
}