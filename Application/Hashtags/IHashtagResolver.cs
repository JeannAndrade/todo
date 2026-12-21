using Domain.Hashtags;

namespace Application.Hashtags
{
    public interface IHashtagResolver
    {
        Task<IReadOnlyCollection<Hashtag>> ResolveAsync(IEnumerable<string> nomes);
    }
}