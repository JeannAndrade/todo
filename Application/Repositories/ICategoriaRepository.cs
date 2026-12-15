using Domain.Categorias;

namespace Application.Repositories;

public interface ICategoriaRepository
{
    Task<IEnumerable<Categoria>> GetAllAsync(CategoriaParameters categoriaParameters, bool trackChanges);
    Task<Categoria?> GetCategoriaAsync(Guid categoriaId, bool trackChanges);
    Task<Categoria?> GetCategoriaDefaultAsync();
    void CreateCategoria(Categoria categoria);
    void DeleteCategoria(Categoria categoria);
}
