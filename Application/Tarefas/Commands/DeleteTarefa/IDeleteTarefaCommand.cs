namespace Application.Tarefas.Commands.DeleteTarefa
{
    public interface IDeleteTarefaCommand
    {
        Task ExecuteAsync(Guid categoriaId, Guid tarefaId);
    }
}