using BassPulse.AppDomain.Models.AudioStem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BassPulse.GrainInterfaces.Stem
{
    // POCO
    [GenerateSerializer]
    public class StemState
    {
        [Id(0)] public ExtractingStemState State { get; init; } = ExtractingStemState.None;
        [Id(1)] public string FileName { get; init; } = string.Empty;
        [Id(2)] public string FilePath { get; init; } = string.Empty;
        [Id(3)] public string WebPath { get; init; } = string.Empty;
    }
}
