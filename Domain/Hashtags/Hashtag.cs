using Domain.Tarefas;
using LumiaFoundation.Core.Domain;

namespace Domain.Hashtags
{
    public class Hashtag : Entity
    {
        public string Nome { get; set; } = string.Empty;

        public string NomeNormalizado { get; set; } = string.Empty;

        public ICollection<Tarefa> Tarefas { get; set; } = [];
    }
}