using Application.Repositories;
using Application.Tarefas.Commands.CreateTarefa;
using Application.Tarefas.Commands.DeleteTarefa;
using Application.Tarefas.Commands.UpdateTarefa;
using Application.Tarefas.Queries.GetTarefa;
using LumiaFoundation.AspNetCore.Api.ActionFilters;
using Microsoft.AspNetCore.Mvc;
using Service.Tarefas.DTOs;
using Application.Tarefas.Queries.GetTarefaList;

namespace Service.Tarefas;

[Route("api/categorias/{categoriaId}/tarefas")]
[ApiController]
public class TarefaController(
    ICreateTarefaCommand createTarefaCommand,
    IDeleteTarefaCommand deleteTarefaCommand,
    IUpdateTarefaCommand updateTarefaCommand,
    IGetTarefasListQuery getTarefasListQuery,
    IGetTarefaQuery getTarefaPorIdQuery
) : ControllerBase
{
    private readonly ICreateTarefaCommand _createTarefaCommand = createTarefaCommand;
    private readonly IDeleteTarefaCommand _deleteTarefaCommand = deleteTarefaCommand;
    private readonly IUpdateTarefaCommand _updateTarefaCommand = updateTarefaCommand;
    private readonly IGetTarefasListQuery _getTarefasListQuery = getTarefasListQuery;
    private readonly IGetTarefaQuery _getTarefaPorIdQuery = getTarefaPorIdQuery;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TarefaDto>>> GetTarefasForCategoria(Guid categoriaId, [FromQuery] TarefaParameters tarefaParameters)
    {
        /* var caetgoria = await _repository.Categoria.GetCategoriaAsync(categoriaId, trackChanges: false);
        if (caetgoria == null)
        {
            _logger.LogInfo($"Categoria with id: {categoriaId} doesn't exist in the database.");
            return NotFound();
        } */
        var tarefas = await _getTarefasListQuery.ExecuteAsync(categoriaId, tarefaParameters);

        return Ok(TarefaDto.FromApplication(tarefas));
    }

    [HttpGet("{id}", Name = "GetTarefaPorCategoria")]
    public async Task<ActionResult<TarefaDto>> GetTarefaPorCategoria(Guid categoriaId, Guid id)
    {
        var tarefa = await _getTarefaPorIdQuery.ExecuteAsync(categoriaId, id);
        return Ok(TarefaDto.FromApplication(tarefa));
    }

    [HttpPost]
    [ServiceFilter(typeof(DtoNotEmptyValidationAttribute))]
    public async Task<ActionResult<TarefaDto>> CreateTarefaForCategoria(Guid categoriaId, [FromBody] TarefaForCreationDto tarefa)
    {
        //TODO fazer o validador da categoriaId

        var createdTarefa = await _createTarefaCommand.ExecuteAsync(tarefa.ToModelForCreation(categoriaId));

        return CreatedAtRoute(
            "GetTarefaPorCategoria",
             new
             {
                 categoriaId,
                 id = createdTarefa.Id
             },
            createdTarefa);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTarefaForCategoria(Guid categoriaId, Guid id)
    {
        await _deleteTarefaCommand.ExecuteAsync(categoriaId, id);
        return NoContent();
    }

    [HttpPut("{id}")]
    [ServiceFilter(typeof(DtoNotEmptyValidationAttribute))]
    public async Task<ActionResult<TarefaDto>> UpdateTarefaForCategoria(Guid categoriaId, Guid id, [FromBody] TarefaForUpdateDto tarefa)
    {
        await _updateTarefaCommand.ExecuteAsync(tarefa.ToModelForUpdate(), categoriaId, id);

        return NoContent();
    }
}