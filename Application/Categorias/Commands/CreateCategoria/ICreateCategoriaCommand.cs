namespace Application.Categorias.Commands.CreateCategoria;

public interface ICreateCategoriaCommand
{
    Task<CategoriaModel> ExecuteAsync(CategoriaModelForCreation categoriaModel);
}
