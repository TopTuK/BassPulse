using BassPulse.WebApi.Models.Project;

namespace BassPulse.WebApi.Services.Project
{
    public interface IProjectCacheService
    {
        void SetGrainId(int id, int userId, Guid grainId);
        ProjectIdsMap? GetGrainId(int userId, int projectId);
    }
}
