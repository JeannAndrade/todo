using Domain.Categorias;
using Domain.Hashtags;
using Domain.Tarefas;
using Application.Hashtags;
using Application.Tarefas.Commands.UpdateTarefa;
using Persistence.Management;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Persistence;
using Persistence.Context;
using Persistence.Extensions;
using Persistence.Extensions.Utility;

namespace Persistence.Test;

public class PersistenceRepositoryTests
{
    private static (SqliteConnection Connection, TodoDbContext Context) CreateContext()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        var context = new TodoDbContext(new DbContextOptionsBuilder<TodoDbContext>().UseSqlite(connection).Options);
        context.Database.EnsureCreated();
        return (connection, context);
    }

    [Fact]
    public async Task Categoria_repository_reads_creates_deletes_and_finds_default()
    {
        var (connection, db) = CreateContext();
        await using var _ = connection;
        await using var __ = db;
        var repository = new CategoriaRepository(db);
        var casa = new Categoria { Nome = "Casa" };
        var def = new Categoria { Nome = "Default" };
        repository.CreateCategoria(casa); repository.CreateCategoria(def); await db.SaveChangesAsync();

        Assert.Equal(2, (await repository.GetAllAsync(new(), false)).Count());
        Assert.Equal("Casa", (await repository.GetCategoriaAsync(casa.Id, false))!.Nome);
        Assert.Equal(def.Id, (await repository.GetCategoriaDefaultAsync())!.Id);
        Assert.Null(await repository.GetCategoriaAsync(Guid.NewGuid(), false));
        repository.DeleteCategoria(casa); await db.SaveChangesAsync();
        Assert.Null(await repository.GetCategoriaAsync(casa.Id, false));
    }

    [Fact]
    public async Task Tarefa_repository_filters_includes_and_sorts()
    {
        var (connection, db) = CreateContext();
        await using var _ = connection;
        await using var __ = db;
        var categoria = new Categoria { Nome = "Casa" };
        var other = new Categoria { Nome = "Trabalho" };
        db.Categorias.AddRange(categoria, other);
        var tag = new Hashtag { Nome = "casa", NomeNormalizado = "casa" };
        var done = new Tarefa { Descricao = "Z tarefa", CategoriaId = categoria.Id, Categoria = categoria, Finalizada = true, Hashtags = [tag] };
        var openZ = new Tarefa { Descricao = "Z tarefa", CategoriaId = categoria.Id, Categoria = categoria };
        var openA = new Tarefa { Descricao = "A tarefa", CategoriaId = categoria.Id, Categoria = categoria };
        var outside = new Tarefa { Descricao = "Outro", CategoriaId = other.Id, Categoria = other };
        db.Tarefas.AddRange(done, openZ, openA, outside); await db.SaveChangesAsync(); db.ChangeTracker.Clear();
        var repository = new TarefaRepository(db);

        var list = (await repository.GetTarefasAsync(categoria.Id, new(), false)).ToList();
        Assert.Equal(new[] { "A tarefa", "Z tarefa", "Z tarefa" }, list.Select(t => t.Descricao));
        Assert.Equal("casa", Assert.Single(list.Single(t => t.Finalizada).Hashtags).Nome);
        Assert.Equal(3, (await repository.GetTarefasAsync(categoria.Id, new() { OrderBy = "Descricao desc" }, false)).Count());
        Assert.Null(await repository.GetTarefaAsync(categoria.Id, outside.Id, false));
        Assert.Equal(openA.Id, (await repository.GetTarefaAsync(categoria.Id, openA.Id, false))!.Id);
    }

    [Fact]
    public async Task Hashtag_repository_finds_by_normalized_name_and_unique_index_is_enforced()
    {
        var (connection, db) = CreateContext();
        await using var _ = connection;
        await using var __ = db;
        var first = new Hashtag { Nome = "DotNet", NomeNormalizado = "dotnet" };
        db.Hashtags.Add(first); await db.SaveChangesAsync();
        var repository = new HashtagRepository(db);
        Assert.Equal(first.Id, (await repository.GetHashtagByNomeNormalizadoAsync("dotnet", false))!.Id);
        Assert.Null(await repository.GetHashtagByNomeNormalizadoAsync("missing", false));
        db.Hashtags.Add(new Hashtag { Nome = "dotnet", NomeNormalizado = "dotnet" });
        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }

    [Fact]
    public async Task Update_tarefa_can_finish_task_while_reusing_existing_hashtag()
    {
        var (connection, db) = CreateContext();
        await using var _ = connection;
        await using var __ = db;
        var categoria = new Categoria { Nome = "Casa" };
        var hashtag = new Hashtag { Nome = "casa", NomeNormalizado = "casa" };
        db.AddRange(categoria, hashtag);
        await db.SaveChangesAsync();
        var tarefa = new Tarefa { Descricao = "Arrumar", Categoria = categoria, CategoriaId = categoria.Id, Hashtags = [hashtag] };
        db.Tarefas.Add(tarefa);
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();

        var command = new UpdateTarefaCommand(new RepositoryManager(db), new HashtagResolver(new RepositoryManager(db)));
        var result = await command.ExecuteAsync(
            new TarefaModelForUpdate { Descricao = "Arrumar #CASA", Finalizada = true, CategoriaId = categoria.Id },
            categoria.Id,
            tarefa.Id);

        Assert.True(result.Finalizada);
        Assert.Equal("Arrumar", result.Descricao);
        Assert.Equal("CASA", Assert.Single(result.Hashtags));
        db.ChangeTracker.Clear();
        var persisted = await db.Tarefas.Include(t => t.Hashtags).SingleAsync(t => t.Id == tarefa.Id);
        Assert.True(persisted.Finalizada);
        Assert.Equal("casa", Assert.Single(persisted.Hashtags).NomeNormalizado, ignoreCase: true);
        Assert.Equal(2, await db.Hashtags.CountAsync());
    }

    [Fact]
    public void Order_builder_ignores_unknown_and_empty_fields()
    {
        Assert.Equal("Descricao descending", OrderQueryBuilder.CreateOrderQuery<Tarefa>("descricao desc, bad, finalizada"));
        Assert.Equal(string.Empty, OrderQueryBuilder.CreateOrderQuery<Tarefa>(",unknown,"));
    }

    [Fact]
    public void Sort_extensions_use_defaults_and_valid_requested_order()
    {
        var tasks = new[]
        {
            new Tarefa { Descricao = "Z", Finalizada = false },
            new Tarefa { Descricao = "A", Finalizada = false },
            new Tarefa { Descricao = "B", Finalizada = true }
        }.AsQueryable();
        Assert.Equal(new[] { "A", "Z", "B" }, tasks.Sort("").Select(t => t.Descricao));
        Assert.Equal(new[] { "A", "Z" }, tasks.Sort("Unknown").Take(2).Select(t => t.Descricao));
        Assert.Equal(new[] { "Z", "B", "A" }, tasks.Sort("Descricao desc").Select(t => t.Descricao));

        var categories = new[] { new Categoria { Nome = "Z" }, new Categoria { Nome = "A" } }.AsQueryable();
        Assert.Equal(new[] { "A", "Z" }, categories.Sort("").Select(c => c.Nome));
        Assert.Equal(new[] { "Z", "A" }, categories.Sort("Nome desc").Select(c => c.Nome));
    }
}
