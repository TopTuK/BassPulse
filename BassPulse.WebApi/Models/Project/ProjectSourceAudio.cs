namespace BassPulse.WebApi.Models.Project
{
    public class ProjectSourceAudio(string fileName, string filePath, string webPath)
    {
        public string FileName { get; init; } = fileName;
        public string FilePath { get; init; } = filePath;
        public string WebPath { get; init; } = webPath;
    }
}
