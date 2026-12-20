using Application.Categorias.Commands.CreateCategoria;
using Application.Categorias.Commands.DeleteCategoria;
using Application.Categorias.Commands.UpdateCategoria;
using Application.Categorias.Queries.GetCategoria;
using Application.Categorias.Queries.GetCategoriasList;
using Application.Repositories;
using LumiaFoundation.AspNetCore.Api.ActionFilters;
using Microsoft.AspNetCore.Mvc;
using Service.Categorias.DTOs;
using CategoriaDto = Service.Categorias.DTOs.CategoriaDto;

namespace Service.Categorias;

[Route("api/categorias")]
[ApiController]
public class CategoriaController(
    ICreateCategoriaCommand createCategoriaCommand,
    IDeleteCategoriaCommand deleteCategoriaCommand,
    IUpdateCategoriaCommand updateCategoriaCommand,
    IGetCategoriasListQuery getCategoriasListQuery,
    IGetCategoriaQuery getCategoriaQuery
) : ControllerBase
{
    private readonly ICreateCategoriaCommand _createCategoriaCommand = createCategoriaCommand;
    private readonly IDeleteCategoriaCommand _deleteCategoriaCommand = deleteCategoriaCommand;
    private readonly IUpdateCategoriaCommand _updateCategoriaCommand = updateCategoriaCommand;
    private readonly IGetCategoriasListQuery _getCategoriasListQuery = getCategoriasListQuery;
    private readonly IGetCategoriaQuery _getCategoriaQuery = getCategoriaQuery;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoriaDto>>> GetCategoriasAsync([FromQuery] CategoriaParameters categoriaParameters)
    {
        var categorias = await _getCategoriasListQuery.ExecuteAsync(categoriaParameters);
        return Ok(CategoriaDto.FromApplication(categorias));
    }

    [HttpGet("{id}", Name = "CategoriaById")]
    public async Task<ActionResult<CategoriaDto>> GetCategoria(Guid id)
    {
        var categoria = await _getCategoriaQuery.ExecuteAsync(id);
        return Ok(CategoriaDto.FromApplication(categoria));
    }

    [HttpPost]
    [ServiceFilter(typeof(DtoNotEmptyValidationAttribute))]
    public async Task<ActionResult<CategoriaDto>> CreateCategoria([FromBody] CategoriaForCreationDto categoria)
    {
        var createdCategoria = await _createCategoriaCommand.ExecuteAsync(new CategoriaModelForCreation
        {
            Nome = categoria.Nome
        });

        return CreatedAtRoute(
            "CategoriaById",
            new { id = createdCategoria.Id },
            CategoriaDto.FromApplication(createdCategoria));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCategoria(Guid id)
    {
        await _deleteCategoriaCommand.ExecuteAsync(id);
        return NoContent();
    }

    [HttpPut("{id}")]
    [ServiceFilter(typeof(DtoNotEmptyValidationAttribute))]
    public async Task<ActionResult<CategoriaDto>> UpdateCategoria(Guid id, [FromBody] CategoriaForUpdateDto categoria)
    {
        await _updateCategoriaCommand.ExecuteAsync(new CategoriaModelForUpdate
        {
            Nome = categoria.Nome
        }, id);

        return NoContent();
    }
}
