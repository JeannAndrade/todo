using Application.Repositories;
using LumiaFoundation.EFRepository.Repository;
using Persistence.Context;

namespace Persistence.Management;

public class RepositoryManager(TodoDbContext repositoryContext) : BaseRepositoryManager(repositoryContext), IRepositoryManager
{
    private readonly Lazy<ICategoriaRepository> _categoriaRepository = new(() => new CategoriaRepository(repositoryContext));
    private readonly Lazy<ITarefaRepository> _tarefaRepository = new(() => new TarefaRepository(repositoryContext));
    private readonly Lazy<IHashtagRepository> _hashtagRepository = new(() => new HashtagRepository(repositoryContext));

    public ICategoriaRepository Categoria => _categoriaRepository.Value;
    public ITarefaRepository Tarefa => _tarefaRepository.Value;
    public IHashtagRepository Hashtag => _hashtagRepository.Value;
}
