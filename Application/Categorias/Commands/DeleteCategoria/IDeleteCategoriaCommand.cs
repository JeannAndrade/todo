namespace Application.Categorias.Commands.DeleteCategoria;

public interface IDeleteCategoriaCommand
{
    Task ExecuteAsync(Guid categoriaId);
}
