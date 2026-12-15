namespace Application.Categorias.Queries.GetCategoria;

public interface IGetCategoriaQuery
{
    Task<CategoriaModel> ExecuteAsync(Guid categoriaId);
}
