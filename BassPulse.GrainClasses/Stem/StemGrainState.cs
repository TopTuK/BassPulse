using BassPulse.AppDomain.Models.AudioStem;
using BassPulse.GrainInterfaces.Stem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BassPulse.GrainClasses.Stem
{
    [GenerateSerializer]
    public class StemGrainState
    {
        [Id(0)] public ExtractingStemState ExtractingState { get; private set; } = ExtractingStemState.None;
        [Id(1)] public string FileName { get; private set; } = string.Empty;
        [Id(2)] public string FilePath { get; private set; } = string.Empty;
        [Id(3)] public string WebPath { get; private set; } = string.Empty;

        public StemGrainState() { }

        public void Apply(StartExtractBassStemEvent @event)
        {
            ExtractingState = ExtractingStemState.ExtractingInProgress;

            FileName = string.Empty;
            FilePath = string.Empty;
            WebPath = string.Empty;
        }

        public void Apply(CompleteExtractBassStemEvent @event)
        {
            FileName = @event.FileName;
            FilePath = @event.FilePath;
            WebPath = @event.WebPath;

            ExtractingState = ExtractingStemState.ExtractingSuccess;
        }

        public void Apply(ErrorExtractBassStemEvent @event)
        {
            ExtractingState = ExtractingStemState.ExtractingError;

            FileName = string.Empty;
            FilePath = string.Empty;
            WebPath = string.Empty;
        }
    }
}
