using Application.Repositories;
using Domain.Hashtags;
using LumiaFoundation.Core.Utils;

namespace Application.Hashtags;

public class HashtagResolver(IRepositoryManager repositoryManager) : IHashtagResolver
{
    private readonly IRepositoryManager _repositoryManager = repositoryManager;

    public async Task<IReadOnlyCollection<Hashtag>> ResolveAsync(IEnumerable<string> nomes)
    {
        var resultado = new List<Hashtag>();
        var jaProcessadas = new HashSet<string>();

        foreach (var nome in nomes)
        {
            var normalizado = TextoHelper.Normalizar(nome);

            if (!jaProcessadas.Add(normalizado))
                continue;

            var existente = await _repositoryManager.Hashtag
                .GetHashtagByNomeNormalizadoAsync(normalizado, true);

            if (existente is not null)
            {
                resultado.Add(existente);
                continue;
            }

            var nova = new Hashtag { Nome = nome, NomeNormalizado = normalizado };
            _repositoryManager.Hashtag.Create(nova);
            resultado.Add(nova);
        }

        return resultado;
    }
}