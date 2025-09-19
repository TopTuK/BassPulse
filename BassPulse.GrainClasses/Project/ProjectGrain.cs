using BassPulse.AppDomain.Models.AudioProject;
using BassPulse.GrainInterfaces.Constants;
using BassPulse.GrainInterfaces.Project;
using BassPulse.GrainInterfaces.Stem;
using Microsoft.Extensions.Logging;
using Orleans.EventSourcing;
using Orleans.Providers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BassPulse.GrainClasses.Project
{
    [StorageProvider(ProviderName = OrleansConstants.AdoStorageProviderName)]
    [LogConsistencyProvider(ProviderName = "LogStorage")]
    public class ProjectGrain : JournaledGrain<ProjectGrainState, IProjectEvent>, IProjectGrain
    {
        private readonly ILogger<IProjectGrain> _logger;

        public ProjectGrain(ILogger<IProjectGrain> logger)
        {
            _logger = logger;
        }

        public async Task<ProjectState> GetProjectState()
        {
            return await Task.FromResult(new ProjectState()
            {
                Id = State.Id,
                FileName = State.FileName,
                FilePath = State.FilePath,
                WebPath = State.WebPath,

                HasStem = State.HasStem,
                HasTab = State.HasTab,
            });
        }

        public async Task SetupProject(int projectId, string fileName, string filePath, string webPath)
        {
            _logger.LogInformation("ProjectGrain::SetupProject: start setup project grain. " +
                "Id={prjId}, FileName={fileName}", projectId, fileName);

            RaiseEvent(new SetupProjectEvent()
            {
                Id = projectId,
                FileName = fileName,
                FilePath = filePath,
                WebPath = webPath
            });
            await ConfirmEvents();

            _logger.LogInformation("ProjectGrain::SetupProject: end setup project grain. " +
                "Id={prjId}, FileName={fileName}", projectId, fileName);
        }

        public async Task<Guid> ExtractBassStem()
        {
            var grainId = this.GetPrimaryKey();
            _logger.LogInformation("ProjectGrain::ExtractBassStem: raise extract bass stem event. " +
                "GrainId={grainId} ProjectId={projectId} FileName={fileName} HasStem={hasStem}",
                grainId, State.Id, State.FileName, State.HasStem);

            var webRootPath = Path.GetDirectoryName(State.WebPath) ?? string.Empty;
            _logger.LogInformation("ProjectGrain::ExtractBassStem: start extraction bass stem from source. " +
                "FileName={fileName} FilePath={filePath} WebRootPath={webRootPath}",
                State.FileName, State.FilePath, webRootPath);
            var stemGrain = GrainFactory.GetGrain<IStemGrain>(grainId);
            var extractTaskId = await stemGrain.StartExtractBassStem(State.FileName, State.FilePath, webRootPath);

            _logger.LogInformation("ProjectGrain::ExtractBassStem: extracting in progress. Set state HasStem=True. " +
                "GrainId={grainId}, ProjectId={projectId}", grainId, State.Id);
            RaiseEvent(new ExtractProjectBassStemEvent());
            await ConfirmEvents();

            return extractTaskId;
        }
    }
}
