
using BassPulse.GrainInterfaces.Project;
using BassPulse.GrainInterfaces.Stem;
using BassPulse.UserProjectService;
using BassPulse.WebApi.Models.Stem;
using BassPulse.WebApi.Services.Project;
using Grpc.Core;
using static BassPulse.UserProjectService.UserProjectService;

namespace BassPulse.WebApi.Services.Audio
{
    public class AudioService : IAudioService
    {
        private readonly ILogger<AudioService> _logger;

        private readonly UserProjectServiceClient _userProjectServiceClient;
        private readonly IClusterClient _clusterClient;
        private readonly IProjectCacheService _projectCacheService;

        public AudioService(ILogger<AudioService> logger, UserProjectServiceClient projectServiceClient,
            IClusterClient clusterClient, IProjectCacheService cacheService)
        {
            _logger = logger;

            _userProjectServiceClient = projectServiceClient;
            _clusterClient = clusterClient;
            _projectCacheService = cacheService;
        }

        private async Task<Guid> GetProjectGrainIdAsync(int userId, int projectId)
        {
            _logger.LogInformation("AudioService::GetProjectGrainIdAsync: start get project grain id. " +
                "UserId={userId} ProjectId={projectId}", userId, projectId);

            Guid grainId;
            var pIds = _projectCacheService.GetGrainId(userId, projectId);
            if (pIds != null)
            {
                _logger.LogInformation("AudioService::GetProjectGrainIdAsync: got grainId from cache. " +
                    "GrainId={grainId}", pIds.GrainId);
                grainId = pIds.GrainId;
            }
            else
            {
                var userProjectInfo = new UserProjectInfo()
                {
                    UserId = userId,
                    ProjectId = projectId
                };
                _logger.LogInformation("AudioService::GetProjectGrainIdAsync: remote call of GetUserProjectAsync. " +
                    "UserId={userId}, ProjectId={projectId}", userId, projectId);
                var userProject = await _userProjectServiceClient.GetUserProjectAsync(userProjectInfo);
                _logger.LogInformation("AudioService::GetProjectGrainIdAsync: got user project from remote call of GetUserProjectAsync." +
                    "ProjectId={projectId}, GrainId={grainId}", userProject.Id, userProject.ProjectId);

                grainId = Guid.Parse(userProject.ProjectId);
            }

            _logger.LogInformation("AudioService::GetProjectGrainIdAsync: return result." +
                "GrainId={grainId} UserId={userId} ProjectId={projetId}", grainId, userId, projectId);
            return grainId;
        }

        public async Task<string> ExtractBassStemAsync(int userId, int projectId)
        {
            _logger.LogInformation("AudioService::ExtractBassStemAsync: start extracting bass stem. " +
                "UserId={userId} ProjectId={projectId}", userId, projectId);

            try
            {
                var grainId = await GetProjectGrainIdAsync(userId, projectId);

                _logger.LogInformation("AudioService::ExtractBassStemAsync: get project grain. " +
                    "GrainId={grainId}", grainId);
                var projectGrain = _clusterClient.GetGrain<IProjectGrain>(grainId);

                _logger.LogInformation("AudioService::ExtractBassStemAsync: start extract bass stem. " +
                    "GrainId={grainId}", grainId);
                var taskId = await projectGrain.ExtractBassStem();

                _logger.LogInformation("AudioService::ExtractBassStemAsync: executing extracting of bass stem. " +
                    "GrainId={grainId} TaskId={taskId}", grainId, taskId.ToString("N"));
                return taskId.ToString("N");
            }
            catch (RpcException ex)
            {
                _logger.LogError("AudioService::ExtractBassStemAsync: RPC Exception. Status: {exStatus} " +
                    "Msg: {exMessage}.", ex.StatusCode, ex.Message);

                if (ex.InnerException != null)
                {
                    _logger.LogError("AudioService::ExtractBassStemAsync: RPC Inner EXCEPTION msg: {exMessage}",
                        ex.InnerException.Message);
                }

                throw;
            }
            catch (Exception ex)
            {
                _logger.LogCritical("AudioService::ExtractBassStemAsync: EXCEPTION raised. Msg: {exMsg}",
                    ex.Message);
                throw;
            }
        }

        public async Task<BassStemState> GetBassStemAsync(int userId, int projectId)
        {
            _logger.LogInformation("AudioService::GetBassStemAsync: start get bass stem state. " +
                "UserId={userId} ProjectId={projectId}", userId, projectId);

            try
            {
                var grainId = await GetProjectGrainIdAsync(userId, projectId);

                _logger.LogInformation("AudioService::GetBassStemAsync: get stem grain. " +
                    "GrainId={grainId}", grainId);
                var stemGrain = _clusterClient.GetGrain<IStemGrain>(grainId);

                var stemState = await stemGrain.GetStemState();
                _logger.LogInformation("AudioService::GetBassStemAsync: return stem state. " +
                    "GrainId={grainId} StemState={stemState}", grainId, stemState.State);
                return new BassStemState()
                {
                    State = stemState.State,
                    FileName = stemState.FileName,
                    FilePath = stemState.FilePath,
                    WebPath = stemState.WebPath,
                };
            }
            catch (RpcException ex)
            {
                _logger.LogError("AudioService::GetBassStemAsync: RPC Exception. Status: {exStatus} " +
                    "Msg: {exMessage}.", ex.StatusCode, ex.Message);

                if (ex.InnerException != null)
                {
                    _logger.LogError("AudioService::GetBassStemAsync: RPC Inner EXCEPTION msg: {exMessage}",
                        ex.InnerException.Message);
                }

                throw;
            }
            catch (Exception ex)
            {
                _logger.LogCritical("AudioService::GetBassStemAsync: EXCEPTION raised. Msg: {exMsg}",
                    ex.Message);
                throw;
            }
        }
    }
}
