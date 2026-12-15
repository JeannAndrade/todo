using Application.Repositories;
using LumiaFoundation.Core.Domain.Exceptions;
using LumiaFoundation.Core.Validators;

namespace Application.Categorias.Commands.UpdateCategoria;

public class UpdateCategoriaCommand(IRepositoryManager repositoryManager) : IUpdateCategoriaCommand
{
    private readonly IRepositoryManager _repositoryManager = repositoryManager;

    public async Task<CategoriaModel> ExecuteAsync(CategoriaModelForUpdate categoriaModel, Guid categoriaId)
    {
        CommandValidator.Validate(categoriaModel);

        var categoria = await _repositoryManager.Categoria.GetCategoriaAsync(categoriaId, trackChanges: true)
            ?? throw new EntityNotFoundException("Categoria não encontrada");

        categoria.Nome = categoriaModel.Nome;
        await _repositoryManager.SaveAsync();

        return CategoriaModel.FromDomain(categoria);
    }
}
