using BassPulse.AppDomain.Models.AudioStem;

namespace BassPulse.WebApi.Models.Stem
{
    public class BassStemState
    {
        public ExtractingStemState State { get; init; }
        public string FileName { get; init; } = string.Empty;
        public string FilePath { get; init; } = string.Empty;
        public string WebPath { get; init; } = string.Empty;
    }
}
