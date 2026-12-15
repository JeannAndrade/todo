namespace Application.Tarefas.Commands.UpdateTarefa
{
    public interface IUpdateTarefaCommand
    {
        Task<TarefaModel> ExecuteAsync(TarefaModelForUpdate tarefaModel, Guid CategoriaId, Guid tarefaId);
    }
}