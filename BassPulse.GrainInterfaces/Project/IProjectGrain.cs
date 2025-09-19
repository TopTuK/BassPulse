using BassPulse.AppDomain.Models.AudioProject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BassPulse.GrainInterfaces.Project
{
    public interface IProjectGrain : IGrainWithGuidKey
    {
        Task<ProjectState> GetProjectState();
        
        Task SetupProject(int projectId, string fileName, string filePath, string webPath);
        Task<Guid> ExtractBassStem();
    }
}
