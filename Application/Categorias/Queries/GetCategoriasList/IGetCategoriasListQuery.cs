using Application.Repositories;

namespace Application.Categorias.Queries.GetCategoriasList;

public interface IGetCategoriasListQuery
{
    Task<List<CategoriaModel>> ExecuteAsync(CategoriaParameters parameters);
}
