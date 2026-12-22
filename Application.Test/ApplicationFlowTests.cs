using Application.Categorias;
using Application.Categorias.Commands.CreateCategoria;
using Application.Categorias.Commands.DeleteCategoria;
using Application.Categorias.Commands.UpdateCategoria;
using Application.Categorias.Queries.GetCategoria;
using Application.Categorias.Queries.GetCategoriasList;
using Application.Hashtags;
using Application.Repositories;
using Application.Tarefas;
using Application.Tarefas.Commands.CreateTarefa;
using Application.Tarefas.Commands.DeleteTarefa;
using Application.Tarefas.Commands.UpdateTarefa;
using Application.Tarefas.Queries.GetTarefa;
using Application.Tarefas.Queries.GetTarefaList;
using Domain.Categorias;
using Domain.Hashtags;
using Domain.Tarefas;
using LumiaFoundation.Core.Domain.Exceptions;

namespace Application.Test;

public class ApplicationFlowTests
{
    [Fact]
    public async Task Create_categoria_maps_and_saves()
    {
        var repo = new FakeRepositoryManager();
        var result = await new CreateCategoriaCommand(repo).ExecuteAsync(new() { Nome = "Casa" });

        Assert.Equal("Casa", result.Nome);
        Assert.Equal("Casa", Assert.Single(repo.Categorias.Created).Nome);
        Assert.Equal(1, repo.SaveCount);
    }

    [Fact]
    public async Task Update_categoria_changes_existing_and_saves()
    {
        var repo = new FakeRepositoryManager();
        var categoria = new Categoria { Nome = "Antes" };
        repo.Categorias.Single = categoria;

        var result = await new UpdateCategoriaCommand(repo).ExecuteAsync(new() { Nome = "Depois" }, categoria.Id);

        Assert.Equal("Depois", categoria.Nome);
        Assert.Equal(categoria.Id, result.Id);
        Assert.Equal(1, repo.SaveCount);
        Assert.True(repo.Categorias.LastTrackChanges);
    }

    [Fact]
    public async Task Categoria_queries_map_one_and_many()
    {
        var repo = new FakeRepositoryManager();
        var categoria = new Categoria { Nome = "Casa" };
        repo.Categorias.Single = categoria;
        repo.Categorias.Items = [categoria, new Categoria { Nome = "Trabalho" }];

        Assert.Equal("Casa", (await new GetCategoriaQuery(repo).ExecuteAsync(categoria.Id)).Nome);
        Assert.Equal(2, (await new GetCategoriasListQuery(repo).ExecuteAsync(new())).Count);
        Assert.False(repo.Categorias.LastTrackChanges);
    }

    [Fact]
    public async Task Delete_categoria_deletes_and_saves()
    {
        var repo = new FakeRepositoryManager();
        var categoria = new Categoria(); repo.Categorias.Single = categoria;
        await new DeleteCategoriaCommand(repo).ExecuteAsync(categoria.Id);
        Assert.Same(categoria, repo.Categorias.Deleted);
        Assert.Equal(1, repo.SaveCount);
    }

    [Fact]
    public async Task Create_tarefa_extracts_and_resolves_hashtags()
    {
        var repo = new FakeRepositoryManager();
        var resolver = new FakeHashtagResolver { Result = [new Hashtag { Nome = "dotnet" }] };
        var input = new TarefaModelForCreation { Descricao = "Estudar #dotnet", CategoriaId = Guid.NewGuid() };

        var result = await new CreateTarefaCommand(repo, resolver).ExecuteAsync(input);

        Assert.Equal("Estudar", result.Descricao);
        Assert.Equal("Estudar", input.Descricao);
        Assert.Equal("dotnet", Assert.Single(result.Hashtags));
        Assert.Single(resolver.Names);
        Assert.Equal(1, repo.SaveCount);
    }

    [Fact]
    public async Task Update_tarefa_replaces_values_and_hashtags()
    {
        var repo = new FakeRepositoryManager();
        var tarefa = new Tarefa { Descricao = "Old" };
        tarefa.Hashtags.Add(new Hashtag { Nome = "old" });
        repo.Tarefas.Single = tarefa;
        var resolver = new FakeHashtagResolver { Result = [new Hashtag { Nome = "new" }] };

        var result = await new UpdateTarefaCommand(repo, resolver).ExecuteAsync(
            new() { Descricao = "New #new", Finalizada = true }, Guid.NewGuid(), tarefa.Id);

        Assert.Equal("New", tarefa.Descricao);
        Assert.True(tarefa.Finalizada);
        Assert.Equal("new", Assert.Single(result.Hashtags));
        Assert.Same(tarefa, repo.Tarefas.Updated);
        Assert.Equal(1, repo.SaveCount);
    }

    [Fact]
    public async Task Tarefa_queries_map_single_and_list()
    {
        var repo = new FakeRepositoryManager();
        var tarefa = new Tarefa { Descricao = "Task" };
        repo.Tarefas.Single = tarefa;
        repo.Tarefas.Items = [tarefa];
        Assert.Equal("Task", (await new GetTarefaQuery(repo).ExecuteAsync(Guid.NewGuid(), tarefa.Id)).Descricao);
        Assert.Equal(1, (await new GetTarefasListQuery(repo).ExecuteAsync(Guid.NewGuid(), new())).Count);
        Assert.False(repo.Tarefas.LastTrackChanges);
    }

    [Fact]
    public async Task Delete_tarefa_checks_categoria_then_deletes()
    {
        var repo = new FakeRepositoryManager();
        var tarefa = new Tarefa();
        repo.Categorias.Single = new Categoria(); repo.Tarefas.Single = tarefa;
        await new DeleteTarefaCommand(repo).ExecuteAsync(Guid.NewGuid(), tarefa.Id);
        Assert.Same(tarefa, repo.Tarefas.Deleted);
        Assert.Equal(1, repo.SaveCount);
    }

    [Fact]
    public async Task Missing_entities_raise_not_found()
    {
        var repo = new FakeRepositoryManager();
        await Assert.ThrowsAsync<EntityNotFoundException>(() => new GetCategoriaQuery(repo).ExecuteAsync(Guid.NewGuid()));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => new UpdateCategoriaCommand(repo).ExecuteAsync(new() { Nome = "X" }, Guid.NewGuid()));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => new DeleteCategoriaCommand(repo).ExecuteAsync(Guid.NewGuid()));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => new GetTarefaQuery(repo).ExecuteAsync(Guid.NewGuid(), Guid.NewGuid()));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => new UpdateTarefaCommand(repo, new FakeHashtagResolver()).ExecuteAsync(new() { Descricao = "X" }, Guid.NewGuid(), Guid.NewGuid()));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => new DeleteTarefaCommand(repo).ExecuteAsync(Guid.NewGuid(), Guid.NewGuid()));
    }

    [Fact]
    public async Task Hashtag_resolver_deduplicates_case_insensitively_and_reuses_existing()
    {
        var repo = new FakeRepositoryManager();
        var existing = new Hashtag { Nome = "Casa", NomeNormalizado = "casa" };
        repo.Hashtags.Existing = existing;
        var result = await new HashtagResolver(repo).ResolveAsync(["Casa", "CASA"]);
        Assert.Same(existing, Assert.Single(result));
        Assert.Single(repo.Hashtags.Lookups is 1 ? new[] { repo.Hashtags.Lookups } : Array.Empty<int>());
        Assert.Empty(repo.Hashtags.Created);
    }

    private sealed class FakeRepositoryManager : IRepositoryManager
    {
        public FakeCategoriaRepository Categorias { get; } = new();
        public FakeTarefaRepository Tarefas { get; } = new();
        public FakeHashtagRepository Hashtags { get; } = new();
        public ICategoriaRepository Categoria => Categorias;
        public ITarefaRepository Tarefa => Tarefas;
        public IHashtagRepository Hashtag => Hashtags;
        public int SaveCount { get; private set; }
        public Task SaveAsync() { SaveCount++; return Task.CompletedTask; }
    }

    private sealed class FakeCategoriaRepository : ICategoriaRepository
    {
        public Categoria? Single; public IEnumerable<Categoria> Items = []; public List<Categoria> Created = [];
        public Categoria? Deleted; public bool LastTrackChanges;
        public Task<IEnumerable<Categoria>> GetAllAsync(CategoriaParameters p, bool trackChanges) { LastTrackChanges = trackChanges; return Task.FromResult(Items); }
        public Task<Categoria?> GetCategoriaAsync(Guid id, bool trackChanges) { LastTrackChanges = trackChanges; return Task.FromResult(Single); }
        public Task<Categoria?> GetCategoriaDefaultAsync() => Task.FromResult<Categoria?>(null);
        public void CreateCategoria(Categoria c) => Created.Add(c);
        public void DeleteCategoria(Categoria c) => Deleted = c;
    }

    private sealed class FakeTarefaRepository : ITarefaRepository
    {
        public Tarefa? Single; public IEnumerable<Tarefa> Items = []; public Tarefa? Created; public Tarefa? Updated; public Tarefa? Deleted; public bool LastTrackChanges;
        public Task<IEnumerable<Tarefa>> GetTarefasAsync(Guid id, TarefaParameters p, bool trackChanges) { LastTrackChanges = trackChanges; return Task.FromResult(Items); }
        public Task<Tarefa?> GetTarefaAsync(Guid c, Guid id, bool trackChanges) { LastTrackChanges = trackChanges; return Task.FromResult(Single); }
        public void Create(Tarefa t) => Created = t;
        public void Update(Tarefa t) => Updated = t;
        public void Delete(Tarefa t) => Deleted = t;
    }

    private sealed class FakeHashtagRepository : IHashtagRepository
    {
        public Hashtag? Existing; public int Lookups; public List<Hashtag> Created = [];
        public Task<Hashtag?> GetHashtagByNomeNormalizadoAsync(string name, bool trackChanges) { Lookups++; return Task.FromResult(Existing); }
        public void Create(Hashtag hashtag) => Created.Add(hashtag);
    }

    private sealed class FakeHashtagResolver : IHashtagResolver
    {
        public IReadOnlyCollection<Hashtag> Result = [];
        public List<string> Names = [];
        public Task<IReadOnlyCollection<Hashtag>> ResolveAsync(IEnumerable<string> nomes) { Names = nomes.ToList(); return Task.FromResult(Result); }
    }
}
