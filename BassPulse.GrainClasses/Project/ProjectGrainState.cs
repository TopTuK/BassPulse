using BassPulse.AppDomain.Models.AudioProject;
using BassPulse.GrainInterfaces.Project;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BassPulse.GrainClasses.Project
{
    [GenerateSerializer]
    public class ProjectGrainState
    {
        [Id(0)] public int Id { get; private set; } = 0;
        [Id(1)] public string FileName { get; private set; } = string.Empty;
        [Id(2)] public string FilePath { get; private set; } = string.Empty;
        [Id(3)] public string WebPath { get; private set;} = string.Empty;

        [Id(4)] public bool HasStem { get; private set; } = false;
        [Id(5)] public bool HasTab { get; private set; } = false;

        public ProjectGrainState()
        {
        }

        public void Apply(SetupProjectEvent @event)
        {
            Id = @event.Id;
            FileName = @event.FileName;
            FilePath = @event.FilePath;
            WebPath = @event.WebPath;

            HasStem = false;
            HasTab = false;
        }

        public void Apply(ExtractProjectBassStemEvent @event)
        {
            HasStem = true;
        }
    }
}
