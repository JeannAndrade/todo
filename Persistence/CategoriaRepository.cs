
using Application.Repositories;
using Domain.Categorias;
using LumiaFoundation.EFRepository.Repository;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;

namespace Persistence;

public class CategoriaRepository(TodoDbContext repositoryContext) : BaseRepository<Categoria>(repositoryContext), ICategoriaRepository
{

    public async Task<IEnumerable<Categoria>> GetAllAsync(CategoriaParameters categoriaParameters, bool trackChanges) =>
        await FindAll(trackChanges)
        .ToListAsync();

    public async Task<Categoria?> GetCategoriaAsync(Guid categoriaId, bool trackChanges) =>
        await FindByCondition(c => c.Id.Equals(categoriaId), trackChanges)
            .SingleOrDefaultAsync();
    public void CreateCategoria(Categoria categoria) => Create(categoria);

    public void DeleteCategoria(Categoria categoria) => Delete(categoria);

    public async Task<Categoria?> GetCategoriaDefaultAsync() =>
        await FindByCondition(c => c.Nome.Equals("Default"), false)
            .SingleOrDefaultAsync();
}