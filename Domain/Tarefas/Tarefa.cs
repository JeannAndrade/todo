using Domain.Categorias;
using Domain.Hashtags;
using LumiaFoundation.Core.Domain;

namespace Domain.Tarefas;

public class Tarefa : Entity
{
    public string Descricao { get; set; } = string.Empty;
    public bool Finalizada { get; set; }
    public Guid CategoriaId { get; set; }
    public Categoria Categoria { get; set; } = null!;

    public ICollection<Hashtag> Hashtags { get; set; } = [];
}