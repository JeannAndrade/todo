namespace Application.Categorias.Commands.UpdateCategoria;

public interface IUpdateCategoriaCommand
{
    Task<CategoriaModel> ExecuteAsync(CategoriaModelForUpdate categoriaModel, Guid categoriaId);
}
