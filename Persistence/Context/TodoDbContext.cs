using Domain.Categorias;
using Domain.Hashtags;
using Domain.Tarefas;
using LumiaFoundation.EFRepository.Repository;
using Microsoft.EntityFrameworkCore;

namespace Persistence.Context;

public class TodoDbContext(DbContextOptions<TodoDbContext> options) : RepositoryContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(TodoDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
    public DbSet<Tarefa> Tarefas => Set<Tarefa>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Hashtag> Hashtags => Set<Hashtag>();
}