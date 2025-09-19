using BassPulse.AppDomain.Models.AudioProject;
using BassPulse.WebApi.Models.Project;

namespace BassPulse.WebApi.Services.Project
{
    public interface IProjectService
    {
        Task<IEnumerable<IAudioProjectBase>> GetUserProjectsAsync(int userId);

        Task<ProjectMeta?> GetUserProjectAsync(int userId, int projectId);
        Task<IProjectSourceAudio> GetProjectSourceAudioAsync(int userId, int projectId);

        Task<IAudioProjectBase> CreateProjectAsync(int userId, string title, string description, IFormFile file);
        Task<IAudioProjectBase> DeleteProjectAsync(int userId, int projectId);
    }
}
