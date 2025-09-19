using BassPulse.WebApi.Models.Stem;

namespace BassPulse.WebApi.Services.Audio
{
    public interface IAudioService
    {
        Task<string> ExtractBassStemAsync(int userId, int projectId);
        Task<BassStemState> GetBassStemAsync(int userId, int projectId);
    }
}
