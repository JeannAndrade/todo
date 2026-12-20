using Domain.Hashtags;

namespace Application.Repositories
{
    public interface IHashtagRepository
    {
        Task<Hashtag?> GetHashtagByNomeNormalizadoAsync(string nomeNormalizado, bool trackChanges);
        void Create(Hashtag hashtag);
    }
}