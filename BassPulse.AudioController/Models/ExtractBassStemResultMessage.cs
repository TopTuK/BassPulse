namespace BassPulse.AudioController.Models
{
    [GenerateSerializer]
    public class ExtractBassStemResultMessage
    {
        [Id(0)] public string TaskId { get; set; } = string.Empty;
        [Id(1)] public string GrainId { get; set; } = string.Empty;
        [Id(2)] public int ResultCode { get; set; } = -1;
        [Id(3)] public string ErrorMessage { get; set; } = string.Empty;
        [Id(4)] public string FileName { get; set; } = string.Empty;
        [Id(5)] public string FilePath { get; set; } = string.Empty;
        [Id(6)] public string WebRootPath { get; set; } = string.Empty;
    }
}
