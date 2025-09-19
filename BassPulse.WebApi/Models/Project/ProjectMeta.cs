using BassPulse.AppDomain.Models.AudioProject;

namespace BassPulse.WebApi.Models.Project
{
    public class ProjectMeta
    {
        public IAudioProjectBase Project { get; init; }

        public string FileName { get; init; }
        public string FilePath { get; init; }
        public string WebPath { get; init; }

        public bool HasStem { get; init; }
        public bool HasTab { get; init; }

        public ProjectMeta(IAudioProjectBase project, 
            string fileName, string filePath, string webPath, 
            bool hasStem, bool hasTab)
        {
            Project = project;

            FileName = fileName;
            FilePath = filePath;
            WebPath = webPath;
            HasStem = hasStem;

            HasTab = hasTab;
        }
    }
}
