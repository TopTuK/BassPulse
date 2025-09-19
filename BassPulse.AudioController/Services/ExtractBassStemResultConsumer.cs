using BassPulse.AudioController.Models;
using BassPulse.GrainInterfaces.Stem;
using MassTransit;

namespace BassPulse.AudioController.Services
{
    public class ExtractBassStemResultConsumer : IConsumer<ExtractBassStemResultMessage>
    {
        private readonly ILogger<ExtractBassStemResultConsumer> _logger;
        private readonly IClusterClient _clusterClient;
        public ExtractBassStemResultConsumer(ILogger<ExtractBassStemResultConsumer> logger, 
            IClusterClient clusterClient)
        {
            _logger = logger;
            _clusterClient = clusterClient;
        }

        public async Task Consume(ConsumeContext<ExtractBassStemResultMessage> context)
        {
            var message = context.Message;
            _logger.LogInformation("ExtractBassStemResultConsumer::Consume: consumed message. " +
                "TaskId={taskId}, GrainId={grainId}, ResultCode={resultCode}, ErrorMessage={errorMessage}",
                message.TaskId, message.GrainId, message.ResultCode, message.ErrorMessage);

            var grainId = Guid.Parse(message.GrainId);
            var stemGrain = _clusterClient.GetGrain<IStemGrain>(grainId);

            switch (message.ResultCode)
            {
                case 1:
                    _logger.LogInformation("ExtractBassStemResultConsumer::Consume: set bass stem on grain. " +
                        "GrainId={grainId}, FileName={fileName} WebPath={webPath}",
                        grainId, message.FileName, message.WebRootPath);
                    await stemGrain.SetBassStem(message.TaskId, message.FileName, message.FilePath, message.WebRootPath);
                    break;
                default:
                    _logger.LogWarning("ExtractBassStemResultConsumer::Consume: set exatract bass stem failed. " +
                        "GrainId={grainId}", grainId);
                    await stemGrain.SetErrorState(message.TaskId, message.ErrorMessage);
                    break;
            }

            _logger.LogInformation("ExtractBassStemResultConsumer::Consume: consumed message. " +
                "TaskId={taskId}", message.TaskId);
        }
    }
}
