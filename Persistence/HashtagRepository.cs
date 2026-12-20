using Application.Repositories;
using Domain.Hashtags;
using LumiaFoundation.EFRepository.Repository;
using Microsoft.EntityFrameworkCore;
using Persistence.Context;

namespace Persistence
{
    public class HashtagRepository(TodoDbContext repositoryContext) : BaseRepository<Hashtag>(repositoryContext), IHashtagRepository
    {
        public async Task<Hashtag?> GetHashtagByNomeNormalizadoAsync(string nomeNormalizado, bool trackChanges) =>

            await FindByCondition(h => h.NomeNormalizado.Equals(nomeNormalizado), trackChanges).SingleOrDefaultAsync();

    }
}