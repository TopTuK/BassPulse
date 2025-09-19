using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BassPulse.GrainInterfaces.Project
{
    [GenerateSerializer]
    public class ProjectState
    {
        [Id(0)]
        public int Id { get; set; } = -1;
        [Id(1)]
        public string FileName { get; set; } = string.Empty;
        [Id(2)]
        public string FilePath { get; set; } = string.Empty;
        [Id(3)]
        public string WebPath { get; set; } = string.Empty;
        [Id(4)]
        public bool HasStem { get; set; } = false;
        [Id(5)]
        public bool HasTab { get; set; } = false;
    }
}
