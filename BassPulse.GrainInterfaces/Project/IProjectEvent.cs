using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BassPulse.GrainInterfaces.Project
{
    public interface IProjectEvent { }

    [GenerateSerializer]
    public record SetupProjectEvent : IProjectEvent
    {
        [Id(0)] public int Id { get; set; } = 0;
        [Id(1)] public string FileName { get; set; } = string.Empty;
        [Id(2)] public string FilePath { get; set; } = string.Empty;
        [Id(3)] public string WebPath { get; set; } = string.Empty;
    }

    [GenerateSerializer]
    public record ExtractProjectBassStemEvent : IProjectEvent { }
}
