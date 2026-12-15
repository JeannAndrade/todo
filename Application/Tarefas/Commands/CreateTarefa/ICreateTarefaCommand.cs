namespace Application.Tarefas.Commands.CreateTarefa;

public interface ICreateTarefaCommand
{
    Task<TarefaModel> ExecuteAsync(TarefaModelForCreation tarefaModel);
}