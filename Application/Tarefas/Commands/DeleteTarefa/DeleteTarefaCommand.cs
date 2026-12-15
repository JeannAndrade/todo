using Application.Repositories;
using LumiaFoundation.Core.Domain.Exceptions;

namespace Application.Tarefas.Commands.DeleteTarefa
{
    public class DeleteTarefaCommand(IRepositoryManager repository) : IDeleteTarefaCommand
    {
        private readonly IRepositoryManager _repository = repository;

        public async Task ExecuteAsync(Guid categoriaId, Guid tarefaId)
        {
            var categoria = await _repository.Categoria.GetCategoriaAsync(categoriaId, trackChanges: false)
                ?? throw new EntityNotFoundException("Categoria não encontrada");


            var tarefaDb = await _repository.Tarefa.GetTarefaAsync(categoriaId, tarefaId, trackChanges: true)
                ?? throw new EntityNotFoundException("Tarefa não encontrada");

            _repository.Tarefa.Delete(tarefaDb);
            await _repository.SaveAsync();
        }
    }
}