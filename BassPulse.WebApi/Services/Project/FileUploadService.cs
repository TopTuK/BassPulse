
using BassPulse.WebApi.Models.Project;
using Microsoft.Extensions.Options;

namespace BassPulse.WebApi.Services.Project
{
    internal class FileUploadService : IFileUploadService
    {
        private readonly ILogger<IFileUploadService> _logger;

        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly string _uploadPath;

        public FileUploadService(ILogger<IFileUploadService> logger,
            IWebHostEnvironment webHostEnvironment, IOptions<FileUploadSettings> options)
        {
            _logger = logger;
            _webHostEnvironment = webHostEnvironment;
            _uploadPath = options.Value.UploadPath;
        }

        public async Task<(string FileName, string FilePath, string WebPath)> UploadFileAsync(
            IFormFile file, int userId)
        {
            _logger.LogInformation("FileUploadService::UploadFileAsync: start upload file. " +
                "FileName={flnName}. UserId={usrId}",
                file.FileName, userId);

            _logger.LogInformation("FileUploadService::UploadFileAsync: WebRootPath={webRootPath}",
                _webHostEnvironment.WebRootPath);
            var relFilePath = $"{_uploadPath}\\{userId}\\";
            var uploadFolder = Path.Join(_webHostEnvironment.WebRootPath, $"{relFilePath}");
            _logger.LogInformation("FileUploaderService::UploadProject: combined path uploadFolder={upldFld}," +
                " UserId={usrId}", uploadFolder, userId);

            if (!Directory.Exists(uploadFolder))
            {
                Directory.CreateDirectory(uploadFolder);
            }

            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
            var fileGuidName = Guid.NewGuid().ToString("N");
            var fileName = fileExtension != null ? $"{fileGuidName}{fileExtension}" : $"{fileGuidName}";

            relFilePath = Path.Combine(relFilePath, fileName);
            var absFilePath = Path.Combine(uploadFolder, fileName);
            
            _logger.LogInformation("FileUploadService::UploadProject: FileName={flName}, " +
                "AbsFilePath={flPath}, RelFilePath={relFlName}. UserId={usrId}",
                fileName, absFilePath, relFilePath, userId);

            using (var stream = new FileStream(absFilePath, FileMode.Create))
            {
                _logger.LogInformation("FileUploadService::UploadProject: saved file={flName}", fileName);
                await file.CopyToAsync(stream);
            }

            return (fileName, absFilePath, relFilePath);
        }
    }
}
