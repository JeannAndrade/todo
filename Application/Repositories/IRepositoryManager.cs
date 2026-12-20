
namespace Application.Repositories;

public interface IRepositoryManager
{
    Task SaveAsync();
    ITarefaRepository Tarefa { get; }
    ICategoriaRepository Categoria { get; }
    IHashtagRepository Hashtag { get; }
}