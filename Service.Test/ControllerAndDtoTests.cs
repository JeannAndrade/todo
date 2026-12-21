using Application.Categorias;
using Application.Categorias.Commands.CreateCategoria;
using Application.Categorias.Commands.DeleteCategoria;
using Application.Categorias.Commands.UpdateCategoria;
using Application.Categorias.Queries.GetCategoria;
using Application.Categorias.Queries.GetCategoriasList;
using Application.Repositories;
using Application.Tarefas;
using Application.Tarefas.Commands.CreateTarefa;
using Application.Tarefas.Commands.DeleteTarefa;
using Application.Tarefas.Commands.UpdateTarefa;
using Application.Tarefas.Queries.GetTarefa;
using Application.Tarefas.Queries.GetTarefaList;
using Microsoft.AspNetCore.Mvc;
using Service.Categorias;
using Service.Categorias.DTOs;
using Service.Tarefas;
using Service.Tarefas.DTOs;

namespace Service.Test;

public class ControllerAndDtoTests
{
    [Fact]
    public async Task Categoria_controller_returns_expected_results_and_delegates()
    {
        var commands = new CategoriaCommands();
        var queries = new CategoriaQueries();
        var controller = new CategoriaController(commands, commands, commands, queries, queries);
        var id = Guid.NewGuid();
        queries.Items = [new CategoriaModel { Id = id, Nome = "Casa" }];

        Assert.IsType<OkObjectResult>((await controller.GetCategoriasAsync(new())).Result);
        Assert.IsType<OkObjectResult>((await controller.GetCategoria(id)).Result);
        var created = Assert.IsType<CreatedAtRouteResult>((await controller.CreateCategoria(new() { Nome = "Nova" })).Result);
        Assert.Equal("CategoriaById", created.RouteName);
        Assert.Equal("Nova", commands.Created!.Nome);
        Assert.IsType<NoContentResult>((await controller.UpdateCategoria(id, new() { Nome = "Atualizada" })).Result);
        Assert.Equal("Atualizada", commands.Updated!.Nome);
        Assert.IsType<NoContentResult>(await controller.DeleteCategoria(id));
        Assert.Equal(id, commands.DeletedId);
    }

    [Fact]
    public async Task Tarefa_controller_returns_expected_results_and_delegates()
    {
        var commands = new TarefaCommands();
        var queries = new TarefaQueries();
        var controller = new TarefaController(commands, commands, commands, queries, queries);
        var categoriaId = Guid.NewGuid(); var id = Guid.NewGuid();
        queries.Items = [new TarefaModel { Id = id, CategoriaId = categoriaId, Descricao = "Task", Hashtags = ["tag"] }];
        Assert.IsType<OkObjectResult>((await controller.GetTarefasForCategoria(categoriaId, new())).Result);
        Assert.IsType<OkObjectResult>((await controller.GetTarefaPorCategoria(categoriaId, id)).Result);
        var created = Assert.IsType<CreatedAtRouteResult>((await controller.CreateTarefaForCategoria(categoriaId, new("Create", false))).Result);
        Assert.Equal("GetTarefaPorCategoria", created.RouteName);
        Assert.Equal(categoriaId, commands.Created!.CategoriaId);
        Assert.IsType<NoContentResult>((await controller.UpdateTarefaForCategoria(categoriaId, id, new() { Descricao = "Update", Finalizada = true })).Result);
        Assert.Equal(id, commands.UpdatedId);
        Assert.IsType<NoContentResult>(await controller.DeleteTarefaForCategoria(categoriaId, id));
        Assert.Equal(id, commands.DeletedId);
    }

    [Fact]
    public void Dtos_map_application_models_and_creation_inputs()
    {
        var categoria = CategoriaDto.FromApplication(new CategoriaModel { Id = Guid.NewGuid(), Nome = "Casa" });
        Assert.Equal("Casa", categoria.Nome);
        Assert.Equal("Casa", Assert.Single(CategoriaDto.FromApplication([new CategoriaModel { Nome = "Casa" }])).Nome);

        var model = new TarefaModel { Id = Guid.NewGuid(), CategoriaId = Guid.NewGuid(), Descricao = "Task", Finalizada = true, Hashtags = ["x"] };
        var dto = TarefaDto.FromApplication(model);
        Assert.Equal(model.Id, dto.Id); Assert.Equal("Task", dto.Descricao); Assert.True(dto.Finalizada); Assert.Equal("x", Assert.Single(dto.Hashtags));
        Assert.Equal("Task", Assert.Single(TarefaDto.FromApplication([model])).Descricao);

        var create = new TarefaForCreationDto("Create", true).ToModelForCreation(model.CategoriaId);
        Assert.Equal(model.CategoriaId, create.CategoriaId); Assert.Equal("Create", create.Descricao); Assert.True(create.Finalizada);
        var update = new TarefaForUpdateDto { Descricao = "Update", Finalizada = true }.ToModelForUpdate();
        Assert.Equal("Update", update.Descricao); Assert.True(update.Finalizada);
    }

    private sealed class CategoriaCommands : ICreateCategoriaCommand, IUpdateCategoriaCommand, IDeleteCategoriaCommand
    {
        public CategoriaModel? Created; public CategoriaModel? Updated; public Guid DeletedId;
        public Task<CategoriaModel> ExecuteAsync(CategoriaModelForCreation model) { Created = new() { Nome = model.Nome }; return Task.FromResult(Created); }
        public Task<CategoriaModel> ExecuteAsync(CategoriaModelForUpdate model, Guid id) { Updated = new() { Id = id, Nome = model.Nome }; return Task.FromResult(Updated); }
        public Task ExecuteAsync(Guid id) { DeletedId = id; return Task.CompletedTask; }
    }
    private sealed class CategoriaQueries : IGetCategoriasListQuery, IGetCategoriaQuery
    {
        public List<CategoriaModel> Items = [];
        public Task<List<CategoriaModel>> ExecuteAsync(CategoriaParameters p) => Task.FromResult(Items);
        public Task<CategoriaModel> ExecuteAsync(Guid id) => Task.FromResult(Items.FirstOrDefault(x => x.Id == id) ?? new CategoriaModel { Id = id });
    }
    private sealed class TarefaCommands : ICreateTarefaCommand, IUpdateTarefaCommand, IDeleteTarefaCommand
    {
        public TarefaModel? Created; public Guid UpdatedId; public Guid DeletedId;
        public Task<TarefaModel> ExecuteAsync(TarefaModelForCreation model) { Created = new() { CategoriaId = model.CategoriaId, Descricao = model.Descricao }; return Task.FromResult(Created); }
        public Task<TarefaModel> ExecuteAsync(TarefaModelForUpdate model, Guid categoriaId, Guid tarefaId) { UpdatedId = tarefaId; return Task.FromResult(new TarefaModel()); }
        public Task ExecuteAsync(Guid categoriaId, Guid tarefaId) { DeletedId = tarefaId; return Task.CompletedTask; }
    }
    private sealed class TarefaQueries : IGetTarefasListQuery, IGetTarefaQuery
    {
        public List<TarefaModel> Items = [];
        public Task<List<TarefaModel>> ExecuteAsync(Guid id, TarefaParameters p) => Task.FromResult(Items);
        public Task<TarefaModel> ExecuteAsync(Guid categoriaId, Guid id) => Task.FromResult(Items.FirstOrDefault(x => x.Id == id) ?? new TarefaModel { Id = id });
    }
}
