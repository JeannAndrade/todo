using Application.Repositories;
using Domain.Tarefas;
using LumiaFoundation.EFRepository.Repository;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;
using Persistence.Extensions;

namespace Persistence;

public class TarefaRepository(TodoDbContext repositoryContext) : BaseRepository<Tarefa>(repositoryContext), ITarefaRepository
{
    public async Task<IEnumerable<Tarefa>> GetTarefasAsync(Guid categoriaId, TarefaParameters tarefaParameters, bool trackChanges)
    {
        var tarefas = await FindByCondition(e => e.CategoriaId.Equals(categoriaId), trackChanges)
            .Include(t => t.Hashtags)
            .Sort(tarefaParameters.OrderBy)
            .ToListAsync();

        return tarefas;
    }

    public async Task<Tarefa?> GetTarefaAsync(Guid categoriaId, Guid id, bool trackChanges) =>
        await FindByCondition(e => e.CategoriaId.Equals(categoriaId) && e.Id.Equals(id), trackChanges)
            .Include(t => t.Hashtags)
            .SingleOrDefaultAsync();
}