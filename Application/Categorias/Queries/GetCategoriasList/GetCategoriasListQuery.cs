using Application.Repositories;

namespace Application.Categorias.Queries.GetCategoriasList;

public class GetCategoriasListQuery(IRepositoryManager repository) : IGetCategoriasListQuery
{
    private readonly IRepositoryManager _repository = repository;

    public async Task<List<CategoriaModel>> ExecuteAsync(CategoriaParameters parameters)
    {
        var categorias = await _repository.Categoria.GetAllAsync(parameters, trackChanges: false);

        return [.. categorias.Select(CategoriaModel.FromDomain)];
    }
}
