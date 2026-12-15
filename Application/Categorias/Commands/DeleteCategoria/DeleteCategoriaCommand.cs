using Application.Repositories;
using LumiaFoundation.Core.Domain.Exceptions;

namespace Application.Categorias.Commands.DeleteCategoria;

public class DeleteCategoriaCommand(IRepositoryManager repository) : IDeleteCategoriaCommand
{
    private readonly IRepositoryManager _repository = repository;

    public async Task ExecuteAsync(Guid categoriaId)
    {
        var categoria = await _repository.Categoria.GetCategoriaAsync(categoriaId, trackChanges: true)
            ?? throw new EntityNotFoundException("Categoria não encontrada");

        _repository.Categoria.DeleteCategoria(categoria);
        await _repository.SaveAsync();
    }
}
