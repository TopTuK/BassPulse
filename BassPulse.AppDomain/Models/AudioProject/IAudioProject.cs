using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BassPulse.AppDomain.Models.AudioProject
{
    public interface IAudioProjectBase
    {
        // Id in database
        int Id { get; }
        // Guid: GrainId
        string ProjectId { get; }
        string Title { get; }
        string Description { get; }
        DateTime CreatedDate { get; }
    }

    public interface IAudioProject : IAudioProjectBase
    {
        string FileName { get; }
        string FilePath { get; }
        string WebPath { get; }
    }
}
