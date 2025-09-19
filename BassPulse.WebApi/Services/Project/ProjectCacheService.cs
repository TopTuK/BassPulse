
using BassPulse.WebApi.Models.Project;
using Microsoft.Extensions.Caching.Memory;

namespace BassPulse.WebApi.Services.Project
{
    public class ProjectCacheService : IProjectCacheService
    {
        private readonly IMemoryCache _cache;

        public ProjectCacheService(IMemoryCache cache) => _cache = cache;
        public ProjectIdsMap? GetGrainId(int userId, int projectId)
        {
            var map = (ProjectIdsMap?)_cache.Get(projectId);
            if (map == null)
            {
                return null;
            }

            if (map.UserId != userId)
            {
                throw new Exception();
            }
            return map;
        }

        public void SetGrainId(int id, int userId, Guid grainId)
        {
            var ids = new ProjectIdsMap
            {
                Id = id,
                UserId = userId,
                GrainId = grainId
            };
            _cache.Set(id, ids, new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10),
                SlidingExpiration = TimeSpan.FromMinutes(2),
            });
        }
    }
}
