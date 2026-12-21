using Domain.Categorias;
using Domain.Hashtags;
using Domain.Tarefas;

namespace Domain.Test;

public class DomainEntityTests
{
    [Fact]
    public void Categoria_starts_with_empty_tasks_and_accepts_name()
    {
        var categoria = new Categoria { Nome = "Trabalho" };

        Assert.Equal("Trabalho", categoria.Nome);
        Assert.Empty(categoria.Tarefas);
    }

    [Fact]
    public void Tarefa_keeps_values_and_starts_with_empty_hashtags()
    {
        var categoriaId = Guid.NewGuid();
        var tarefa = new Tarefa { Descricao = "Revisar", Finalizada = true, CategoriaId = categoriaId };

        Assert.Equal("Revisar", tarefa.Descricao);
        Assert.True(tarefa.Finalizada);
        Assert.Equal(categoriaId, tarefa.CategoriaId);
        Assert.Empty(tarefa.Hashtags);
    }

    [Fact]
    public void Hashtag_keeps_display_and_normalized_names()
    {
        var hashtag = new Hashtag { Nome = "DotNet", NomeNormalizado = "dotnet" };

        Assert.Equal("DotNet", hashtag.Nome);
        Assert.Equal("dotnet", hashtag.NomeNormalizado);
        Assert.Empty(hashtag.Tarefas);
    }
}
