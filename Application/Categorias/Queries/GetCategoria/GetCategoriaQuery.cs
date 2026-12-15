using Application.Repositories;
using LumiaFoundation.Core.Domain.Exceptions;

namespace Application.Categorias.Queries.GetCategoria;

public class GetCategoriaQuery(IRepositoryManager repositoryManager) : IGetCategoriaQuery
{
    private readonly IRepositoryManager _repository = repositoryManager;

    public async Task<CategoriaModel> ExecuteAsync(Guid categoriaId)
    {
        var categoria = await _repository.Categoria.GetCategoriaAsync(categoriaId, trackChanges: false)
            ?? throw new EntityNotFoundException("Categoria não encontrada");

        return CategoriaModel.FromDomain(categoria);
    }
}
