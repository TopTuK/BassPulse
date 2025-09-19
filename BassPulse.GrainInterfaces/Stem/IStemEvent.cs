using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BassPulse.GrainInterfaces.Stem
{
    public interface IStemEvent { }

    [GenerateSerializer]
    public record StartExtractBassStemEvent : IStemEvent;

    [GenerateSerializer]
    public record CompleteExtractBassStemEvent : IStemEvent
    {
        [Id(0)] public string FileName { get; set; } = string.Empty;
        [Id(1)] public string FilePath { get; set; } = string.Empty;
        [Id(2)] public string WebPath { get; set; } = string.Empty;
    }

    [GenerateSerializer]
    public record ErrorExtractBassStemEvent : IStemEvent;
}
