using BassPulse.AppDomain.Models.AudioProject;
using BassPulse.GrainInterfaces.Project;
using BassPulse.UserProjectService;
using BassPulse.WebApi.Models.Project;
using Grpc.Core;
using static BassPulse.UserProjectService.UserProjectService;

namespace BassPulse.WebApi.Services.Project
{
    internal class ProjectService : IProjectService
    {
        private readonly ILogger<IProjectService> _logger;

        private readonly IFileUploadService _fileUploaderService;
        private readonly UserProjectServiceClient _userProjectServiceClient;
        private readonly IClusterClient _clusterClient;
        private readonly IProjectCacheService _projectCacheService;

        public ProjectService(
            ILogger<IProjectService> logger,
            IFileUploadService fileUploadService,
            UserProjectServiceClient userProjectService,
            IClusterClient clusterClient,
            IProjectCacheService projectCacheService)
        {
            _logger = logger;

            _fileUploaderService = fileUploadService;
            _userProjectServiceClient = userProjectService;
            _clusterClient = clusterClient;

            _projectCacheService = projectCacheService;
        }

        public async Task<IAudioProjectBase> CreateProjectAsync(int userId, string title,
            string description, IFormFile file)
        {
            _logger.LogInformation("ProjectService::CreateProjectAsync: start create new project." +
                "UserId={userId} Title={prjTitle}, FileName={fileName}",
                userId, title, file.FileName);

            try
            {
                // TODO: check user can create new project before uploading file to server
                var fileInfo = await _fileUploaderService.UploadFileAsync(file, userId);
                _logger.LogInformation("ProjectService::CreateProjectAsync: uploaded file to server. " +
                    "UserId={userId} FileName={fileName} FilePath={filePath} WebPath={webPath}",
                    userId, fileInfo.FileName, fileInfo.FilePath, fileInfo.WebPath);

                var createProjectRequest = new CreateProjectRequest
                {
                    UserId = userId,
                    
                    Title = title,
                    Description = description,

                    FileName = file.FileName,
                    FilePath = fileInfo.FilePath,
                    WebPath = fileInfo.WebPath,
                };

                _logger.LogInformation("ProjectService::CreateProjectAsync: call remote AccountService. " +
                    "UserId={userId}, Title={prjTitle}, FileName={fileName}, FilePath={filePath} WebPath={webPath}",
                    createProjectRequest.UserId, createProjectRequest.Title, 
                    createProjectRequest.FileName, createProjectRequest.FilePath, createProjectRequest.WebPath);

                // Remote call AccountService
                var projectInfo = await _userProjectServiceClient.CreateProjectAsync(createProjectRequest);

                _logger.LogInformation("ProjectService::CreateProjectAsync: remote AccountService returned result. " +
                    "Id={prjId}, GrainId={grainId} Title={prjTitle}",
                    projectInfo.Id, projectInfo.ProjectId, projectInfo.Title);
                var userProject = AudioProjectFactory.CreateAudioProject(
                    projectInfo.Id, projectInfo.ProjectId,
                    projectInfo.Title, projectInfo.Description,
                    projectInfo.CreatedDate.ToDateTime());

                var grainId = Guid.Parse(userProject.ProjectId);
                _logger.LogInformation("ProjectService::CreateProjectAsync: configure project grain. " +
                    "Id={prjId}, GrainId={grainId}", projectInfo.Id, grainId);
                
                var projectGrain = _clusterClient.GetGrain<IProjectGrain>(grainId);
                await projectGrain.SetupProject(projectInfo.Id, file.FileName, fileInfo.FilePath, fileInfo.WebPath);
                _projectCacheService.SetGrainId(userProject.Id, userId, grainId); // use cache

                _logger.LogInformation("ProjectService::CreateProjectAsync: project grain is configured. " +
                    "Id={prjId}, GrainId={grainId}", projectInfo.Id, grainId);

                _logger.LogInformation("ProjectService::CreateProjectAsync: return new project. " +
                    "Id={prjId}, GrainId={grainId}, Title={prjtitle}",
                    userProject.Id, userProject.ProjectId, userProject.Title);
                return userProject;
            }
            catch (RpcException ex)
            {
                _logger.LogCritical("ProjectService::CreateProjectAsync: RPC exception raised while creating new project." +
                    "Userid={userId}, Message={exMessage}", userId, ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogCritical("ProjectService::CreateProjectAsync: exception raised while creating new project." +
                    "Userid={userId}, Message={exMessage}", userId, ex.Message);
                throw;
            }
        }

        public async Task<IAudioProjectBase> DeleteProjectAsync(int userId, int projectId)
        {
            _logger.LogInformation("ProjectService::DeleteProjectAsync: start delete user project. " +
                "UserId={userId} ProjectId={projectId}", userId, projectId);

            try
            {
                var userProjectRequest = new UserProjectInfo
                {
                    UserId = userId,
                    ProjectId = projectId
                };

                _logger.LogInformation("ProjectService::DeleteProjectAsync: remote call project of DeleteProjectAsync. " +
                    "UserId={userId}, ProjectId={projectId}", userProjectRequest.UserId, userProjectRequest.ProjectId);
                var userProject = await _userProjectServiceClient.DeleteProjectAsync(userProjectRequest);
                var project = AudioProjectFactory.CreateAudioProject(
                    userProject.Id, userProject.ProjectId,
                    userProject.Title, userProject.Description,
                    userProject.CreatedDate.ToDateTime()
                );
                _logger.LogInformation("ProjectService::DeleteProjectAsync: response of DeleteProjectAsync. " +
                    "Deleted project: Id={projectId} Title={projectTitle} Guid={projectGuid}",
                    project.Id, project.Title, project.ProjectId);

                // TODO: CALL PROJECT DELETION ON GRAINS

                return project;
            }
            catch (RpcException ex)
            {
                _logger.LogError("rojectService::DeleteProjectAsync: RPC Exception. Status: {exStatus} Msg: {exMessage}.",
                    ex.StatusCode, ex.Message);

                if (ex.InnerException != null)
                {
                    _logger.LogError("ProjectService::DeleteProjectAsync: RPC Inner EXCEPTION msg: {exMsg}",
                        ex.InnerException.Message);
                }

                throw;
            }
            catch (Exception ex)
            {
                _logger.LogCritical("ProjectService::DeleteProjectAsync: EXCEPTION raised. Msg: {exMsg}",
                    ex.Message);
                throw;
            }            
        }


        private class ProjectSourceAudio : IProjectSourceAudio
        {
            public int Id { get; init; }
            public string FileName { get; init; }
            public string FilePath { get; init; }
            public string WebPath { get; init; }
            public bool HasStem { get; init; }
            public bool HasTab { get; init; }

            public ProjectSourceAudio(int id, 
                string fileName, string filePath, string webPath,
                bool hasStem, bool hasTab)
            {
                Id = id;
                FileName = fileName;
                FilePath = filePath;
                WebPath = webPath;
                HasStem = hasStem;
                HasTab = hasTab;
            }
        }

        public async Task<IProjectSourceAudio> GetProjectSourceAudioAsync(int userId, int projectId)
        {
            _logger.LogInformation("ProjectService::GetProjectSourceAudioAsync: start get source project audio. " +
                "UserId={userId} ProjectId={projectId}", userId, projectId);

            try
            {
                Guid grainId;
                var pIds = _projectCacheService.GetGrainId(userId, projectId);

                if (pIds != null)
                {
                    _logger.LogInformation("ProjectService::GetProjectSourceAudioAsync: got grainId from cache. " +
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
                    _logger.LogInformation("ProjectService::GetProjectSourceAudioAsync: remote call of GetUserProjectAsync. " +
                        "UserId={userId}, ProjectId={projectId}", userId, projectId);
                    var userProject = await _userProjectServiceClient.GetUserProjectAsync(userProjectInfo);
                    _logger.LogInformation("ProjectService::GetProjectSourceAudioAsync: got user project from remote call of GetUserProjectAsync." +
                        "ProjectId={projectId}, GrainId={grainId}", userProject.Id, userProject.ProjectId);

                    grainId = Guid.Parse(userProject.ProjectId);
                }

                _logger.LogInformation("ProjectService::GetProjectSourceAudioAsync: get projet state from grain. " +
                    "GrainId={grainId}", grainId);
                var projectGrain = _clusterClient.GetGrain<IProjectGrain>(grainId);
                var projectState = await projectGrain.GetProjectState();

                var sourceAudio = new ProjectSourceAudio(projectState.Id,
                    projectState.FileName,
                    projectState.FilePath,
                    projectState.WebPath,
                    projectState.HasStem,
                    projectState.HasTab);
                _logger.LogInformation("ProjectService::GetProjectSourceAudioAsync: got project state from grain. " +
                    "GrainId={grainId}, ProjectId={projectId}, FileName={fileName}, HasStem={hasStem}, HasTab={hasTab}",
                    grainId, sourceAudio.Id, sourceAudio.FileName, sourceAudio.HasStem, sourceAudio.HasTab);
                return sourceAudio;
            }
            catch (Exception ex)
            {
                _logger.LogError("ProjectService::GetProjectSourceAudioAsync: EXCEPTION raised. Msg: {exMsg}",
                    ex.Message);
                throw;
            }
        }

        public async Task<ProjectMeta?> GetUserProjectAsync(int userId, int projectId)
        {
            _logger.LogInformation("ProjectService::GetUserProjectAsync: start get user project. " +
                "UserId={userId} ProjectId={projectId}", userId, projectId);

            try
            {
                var pIds = _projectCacheService.GetGrainId(userId, projectId);

                var userProjectRequest = new UserProjectInfo
                {
                    UserId = userId,
                    ProjectId = projectId
                };

                _logger.LogInformation("ProjectService::GetUserProjectAsync: remote call project of GetUserProjectAsync. " +
                    "UserId={userId}, ProjectId={projectId}", userProjectRequest.UserId, userProjectRequest.ProjectId);

                var userProject = await _userProjectServiceClient.GetUserProjectAsync(userProjectRequest);
                var project = AudioProjectFactory.CreateAudioProject(
                    userProject.Id, userProject.ProjectId,
                    userProject.Title, userProject.Description,
                    userProject.CreatedDate.ToDateTime()
                );

                var grainId = Guid.Parse(userProject.ProjectId);
                _projectCacheService.SetGrainId(project.Id, userId, grainId);

                _logger.LogInformation("ProjectService::GetUserProjectAsync: response of remote DeleteProjectAsync. " +
                    "Deleted project: Id={projectId} Title={projectTitle} Guid={projectGuid}",
                    project.Id, project.Title, project.ProjectId);

                _logger.LogInformation("ProjectService::GetUserProjectAsync: start get project state. " +
                    "ProjectId={projectId} GrainId={grainId}", project.Id, grainId);
                var projectGrain = _clusterClient.GetGrain<IProjectGrain>(grainId);
                var projectState = await projectGrain.GetProjectState();
                _logger.LogInformation("ProjectService::GetUserProjectAsync: got prject state. " +
                    "ProjectId={projectId} GrainId={grainId} HasStem={hasStem} HasTab={hasTab}",
                    project.Id, grainId, projectState.HasStem, projectState.HasTab);

                return new ProjectMeta(project,
                    projectState.FileName, projectState.FilePath, projectState.WebPath,
                    projectState.HasStem, projectState.HasTab);
            }
            catch (RpcException ex)
            {
                _logger.LogError("ProjectService::GetUserProjectAsync: RPC Exception. Status: {exStatus} " +
                    "Msg: {exMessage}.", ex.StatusCode, ex.Message);

                if (ex.InnerException != null)
                {
                    _logger.LogError("ProjectService::GetUserProjectAsync: RPC Inner EXCEPTION msg: {exMsg}",
                        ex.InnerException.Message);
                }

                throw;
            }
            catch (Exception ex)
            {
                _logger.LogCritical("ProjectService::GetUserProjectAsync: EXCEPTION raised. Msg: {exMsg}",
                    ex.Message);
                throw;
            }
        }

        public async Task<IEnumerable<IAudioProjectBase>> GetUserProjectsAsync(int userId)
        {
            _logger.LogInformation("ProjectService::GetUserProjectsAsync: start get user projects. " +
                "UserId={userId}", userId);

            try
            {
                var userInfo = new UserInfo
                {
                    Id = userId,
                };

                _logger.LogInformation("ProjectService::GetUserProjectsAsync: call remote AccountService::GetUserProjects. " +
                    "UserId={userId}", userInfo.Id);
                var userProjects = await _userProjectServiceClient.GetUserProjectsAsync(userInfo);
                _logger.LogInformation("ProjectService::GetUserProjectsAsync: got reponse from AccountService::GetUserProjects. " +
                    "Projects count={prjCount}", userProjects.Projects.Count);

                var projects = userProjects.Projects
                    .Select(p => AudioProjectFactory.CreateAudioProject(
                        p.Id, p.ProjectId, 
                        p.Title, p.Description, 
                        p.CreatedDate.ToDateTime()))
                    .ToList();
                _logger.LogInformation("ProjectService::GetUserProjectsAsync: for UserId={userId} returns {prjCount} projects",
                    userId, projects.Count);
                return projects;

            }
            catch (RpcException ex)
            {
                _logger.LogError("ProjectService::GetUserProjectsAsync: RPC EXCEPTION raised. " +
                    "Status={exStatus} Message={exMsg}", ex.StatusCode, ex.Message);
                if (ex.InnerException != null)
                {
                    _logger.LogError("ProjectService::GetUserProjectsAsync: RPC Inner EXCEPTION msg: {exMsg}",
                        ex.InnerException.Message);
                }
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogCritical("ProjectService::GetUserProjectsAsync: EXCEPTION raised. Msg: {exMsg}",
                    ex.Message);
                throw;
            }
        }
    }
}
