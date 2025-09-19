namespace BassPulse.WebApi.Services.Project
{
    public interface IFileUploadService
    {
        Task<(string FileName, string FilePath, string WebPath)> UploadFileAsync(IFormFile file, int userId);
    }
}
