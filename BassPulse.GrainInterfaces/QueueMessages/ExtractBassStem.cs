using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BassPulse.GrainInterfaces.QueueMessages
{
    [GenerateSerializer]
    public record ExtractBassStem
    {
        [Id(0)] public string TaskId { get; init; } = Guid.NewGuid().ToString("N");
        [Id(1)] public string GrainId { get; init; } = string.Empty;
        [Id(2)] public string FileName { get; init; } = string.Empty;
        [Id(3)] public string FilePath { get; init; } = string.Empty;
        [Id(4)] public string WebRootPath { get; init; } = string.Empty;
    }
}
