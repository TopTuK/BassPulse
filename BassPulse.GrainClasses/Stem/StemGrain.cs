using BassPulse.GrainInterfaces.Constants;
using BassPulse.GrainInterfaces.QueueMessages;
using BassPulse.GrainInterfaces.Stem;
using MassTransit;
using Microsoft.Extensions.Logging;
using Orleans.EventSourcing;
using Orleans.Providers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BassPulse.GrainClasses.Stem
{
    [StorageProvider(ProviderName = OrleansConstants.AdoStorageProviderName)]
    [LogConsistencyProvider(ProviderName = "LogStorage")]
    public class StemGrain : JournaledGrain<StemGrainState, IStemEvent>, IStemGrain
    {
        private readonly ILogger<StemGrain> _logger;
        private readonly ISendEndpointProvider _sendEndpointProvider;

        public StemGrain(ILogger<StemGrain> logger, ISendEndpointProvider sendEndpointProvider)
        {
            _logger = logger;

            _sendEndpointProvider = sendEndpointProvider;
        }

        public async Task<StemState> GetStemState()
        {
            return await Task.FromResult(new StemState()
            {
                State = State.ExtractingState,
                FileName = State.FileName,
                FilePath = State.FilePath,
                WebPath = State.WebPath,
            });
        }

        public async Task<Guid> StartExtractBassStem(string fileName, string filePath, string webRootPath)
        {
            var grainId = this.GetPrimaryKey();
            _logger.LogInformation("StemGrain::StartExtractBassStem: start exctract bass stem from source. " +
                "GrainId={grainId}, FileName={fileName}, FilePath={filePath} WebRootPath={webRootPath}",
                grainId, fileName, filePath, webRootPath);

            var taskId = Guid.NewGuid();
            _logger.LogInformation("StemGrain::StartExtractBassStem: put message to extract bass stem queue. " +
                "TaskId={taskId} GrainId={grainId} FileName={fileName} FilePath={filePath}, WebRootPath={webRootPath}",
                taskId, grainId, fileName, filePath, webRootPath);
            await _sendEndpointProvider.Send(new ExtractBassStem()
            {
                TaskId = taskId.ToString("N"),
                GrainId = grainId.ToString("N"),
                FileName = fileName,
                FilePath = filePath,
                WebRootPath = webRootPath
            });

            _logger.LogInformation("StemGrain::StartExtractBassStem: set state \"Extracting bass Stem\". " +
                "GrainId={grainId}", grainId);
            RaiseEvent(new StartExtractBassStemEvent());
            await ConfirmEvents();

            _logger.LogInformation("StemGrain::StartExtractBassStem: return taskId of extracting bass stem. " +
                "GrainId={grainId} TaskId={taskId}", grainId, taskId);
            return taskId;
        }

        public async Task SetBassStem(string taskId, string fileName, string filePath, string webPath)
        {
            _logger.LogInformation("StemGrain::StartExtractBassStem: complete extracting bass stem. " +
                "TaskId={taskId}, FileName={fileName}, FilePath={filePath}, WEbPath={webPath}",
                taskId, fileName, filePath, webPath);

            RaiseEvent(new CompleteExtractBassStemEvent()
            {
                FileName = fileName,
                FilePath = filePath,
                WebPath = webPath
            });
            await ConfirmEvents();
        }

        public async Task SetErrorState(string taskId, string errorMessage)
        {
            _logger.LogInformation("StemGrain::StartExtractBassStem: error extracting bass stem. " +
                "TaskId={taskId}, ErrorMessage={errorMessage}", taskId, errorMessage);

            RaiseEvent(new ErrorExtractBassStemEvent());
            await ConfirmEvents();
        }
    }
}
