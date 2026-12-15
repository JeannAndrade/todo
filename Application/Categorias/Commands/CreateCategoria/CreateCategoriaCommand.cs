using Application.Repositories;
using LumiaFoundation.Core.Validators;

namespace Application.Categorias.Commands.CreateCategoria;

public class CreateCategoriaCommand(IRepositoryManager repositoryManager) : ICreateCategoriaCommand
{
    private readonly IRepositoryManager _repositoryManager = repositoryManager;

    public async Task<CategoriaModel> ExecuteAsync(CategoriaModelForCreation categoriaModel)
    {
        CommandValidator.Validate(categoriaModel);

        var categoria = categoriaModel.ToDomain();
        _repositoryManager.Categoria.CreateCategoria(categoria);
        await _repositoryManager.SaveAsync();

        return CategoriaModel.FromDomain(categoria);
    }
}
