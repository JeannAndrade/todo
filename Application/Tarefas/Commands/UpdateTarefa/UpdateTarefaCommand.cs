using Application.Repositories;
using Domain.Hashtags;
using Domain.Tarefas;
using LumiaFoundation.Core.Domain.Exceptions;
using LumiaFoundation.Core.Utils;
using LumiaFoundation.Core.Validators;

namespace Application.Tarefas.Commands.UpdateTarefa
{
    public class UpdateTarefaCommand(IRepositoryManager repositoryManager) : IUpdateTarefaCommand
    {
        private readonly IRepositoryManager _repositoryManager = repositoryManager;

        public async Task<TarefaModel> ExecuteAsync(TarefaModelForUpdate tarefaModel, Guid CategoriaId, Guid tarefaId)
        {
            var descricaoTarefa = TextoHelper.ExtrairHashtags(tarefaModel.Descricao, out var hashtags);

            tarefaModel.Descricao = descricaoTarefa;

            CommandValidator.Validate(tarefaModel);

            var tarefa = await _repositoryManager.Tarefa.GetTarefaAsync(CategoriaId, tarefaId, trackChanges: true)
            ?? throw new EntityNotFoundException("Tarefa não encontrada");

            tarefa.Descricao = tarefaModel.Descricao;
            tarefa.Finalizada = tarefaModel.Finalizada;
            tarefa.Hashtags.Clear();

            await HandleHashtags(tarefa, hashtags);

            _repositoryManager.Tarefa.Update(tarefa);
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
                    _repositoryManager.Hashtag.Create(newHashtag);
                    tarefa.Hashtags.Add(newHashtag);
                }
            }
        }
    }
}