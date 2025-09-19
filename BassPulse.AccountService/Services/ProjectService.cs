using BassPulse.AppDomain.Models.AudioProject;
using BassPulse.AppDomain.Repository;
using BassPulse.AppDomain.Repository.Entities;
using BassPulse.UserProjectService;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace BassPulse.AccountService.Services
{
    public class ProjectService(ILogger<ProjectService> logger, AppDbContext dbContext) 
        : UserProjectService.UserProjectService.UserProjectServiceBase
    {
        private readonly ILogger<ProjectService> _logger = logger;
        private readonly AppDbContext _dbContext = dbContext;

        public override async Task<UserProject> CreateProject(CreateProjectRequest request, ServerCallContext context)
        {
            _logger.LogInformation("ProjectService::CreateProject: start create project. " +
                "UserId={userId}, Title={prjTitle}, FileName={fileName}, FilePath={filePath}, WebPath={webPath}",
                request.UserId, request.Title, request.FileName, request.FilePath, request.WebPath);

            try
            {
                var dbUser = await _dbContext.Users
                    .FirstOrDefaultAsync(u => u.Id == request.UserId);
                if (dbUser == null)
                {
                    _logger.LogError("ProjectService::CreateProject: can\'t get user. UserId={usrId}", request.UserId);
                    throw new RpcException(new Status(StatusCode.NotFound, $"User with ID {request.UserId} is not found"));
                }

                var dbProject = new AudioProjectEntity
                {
                    ProjectId = Guid.NewGuid().ToString("N"),

                    Title = request.Title,
                    Description = request.Description,

                    FileName = request.FileName,
                    FilePath = request.FilePath,
                    WebPath = request.WebPath,

                    CreatedDate = DateTime.UtcNow,

                    User = dbUser,
                };

                await _dbContext.AudioProjects.AddAsync(dbProject);
                await _dbContext.SaveChangesAsync();

                _logger.LogInformation("ProjectService::CreateProject: saved new project to database." +
                    "Id={prjId}, GraindId={grainId} UserId={userId}, Title={title}",
                    dbProject.Id, dbProject.ProjectId, dbProject.UserId, dbProject.Title);

                var userProject = new UserProject
                {
                    Id = dbProject.Id,
                    ProjectId = dbProject.ProjectId,
                    Title = dbProject.Title,
                    Description = dbProject.Description,
                    CreatedDate = Timestamp.FromDateTime(dbProject.CreatedDate),
                };
                _logger.LogInformation("ProjectService::CreateProject: return new project. " +
                    "Id={prjId}, GrainId={grainId} Title={title}",
                    userProject.Id, userProject.ProjectId, userProject.Title);
                return userProject;
            }
            catch (Exception ex)
            {
                _logger.LogCritical("ProjectService::CreateProject: EXCEPTION raised. Msg={exMsg}", ex.Message);
                throw new RpcException(new Status(StatusCode.Internal, ex.Message, ex));
            }
        }

        public override async Task<UserProjects> GetUserProjects(
            UserProjectService.UserInfo request, ServerCallContext context)
        {
            _logger.LogInformation("ProjectService::GetUserProjects: start get user projects. " +
                "UserId={userId}", request.Id);

            try
            {
                var dbUser = await _dbContext.Users
                    .Include(u => u.AudioProjects)
                    .FirstOrDefaultAsync(u => u.Id == request.Id);
                if (dbUser == null)
                {
                    _logger.LogError("ProjectService::GetUserProjects: can\'t find user with UserId={usedId}",
                        request.Id);
                    throw new RpcException(new Status(StatusCode.DataLoss, $"Can\'t find user with Id={request.Id}"));
                }

                _logger.LogInformation("ProjectService::GetUserProjects: found user {userId} {userName} with {prjCount}",
                    dbUser.Id, dbUser.FirstName, dbUser.AudioProjects.Count);

                var projects = dbUser.AudioProjects
                    .Select(dbPrj => new UserProject()
                    {
                        Id = dbPrj.Id,
                        ProjectId = dbPrj.ProjectId,
                        Title = dbPrj.Title,
                        Description = dbPrj.Description,
                        CreatedDate = Timestamp.FromDateTime(dbPrj.CreatedDate),
                    })
                    .ToList();
                _logger.LogInformation("ProjectService::GetUserProjects: for UserId={userId} returns " +
                    "{prjCount} projects", dbUser.Id, projects.Count);

                var response = new UserProjects();
                response.Projects.AddRange(projects);

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogCritical("ProjectService::GetUserProjects: EXCEPTION raised. Msg: {exMsg}",
                    ex.Message);
                throw new RpcException(new Status(StatusCode.Internal, ex.Message, ex));
            }
        }

        public override async Task<UserProject> GetUserProject(UserProjectInfo request, ServerCallContext context)
        {
            _logger.LogInformation("ProjectService::GetUserProject: start get user project. " +
                "UserId={userId}, ProjectId={projectId}", request.UserId, request.ProjectId);

            var dbProject = await _dbContext.AudioProjects
                .FirstOrDefaultAsync(p => ((p.UserId == request.UserId) && (p.Id == request.ProjectId)));

            if (dbProject == null)
            {
                _logger.LogError("ProjectService::GetUserProject: can\'t find project. " +
                    "UserId={userId}, ProjeectId={projectId}", request.UserId, request.ProjectId);
                throw new RpcException(new Status(StatusCode.DataLoss, "Can't find project."));
            }

            _logger.LogInformation("ProjectService::GetUserProject: return user project. " +
                        "ProjectId={projectId} Title={prjTitle}", dbProject.Id, dbProject.Title);
            return new UserProject()
            {
                Id = dbProject.Id,
                ProjectId = dbProject.ProjectId,
                Title = dbProject.Title,
                Description = dbProject.Description,
                CreatedDate = Timestamp.FromDateTime(dbProject.CreatedDate),
            };
        }

        public override async Task<UserProject> DeleteProject(UserProjectInfo request, ServerCallContext context)
        {
            _logger.LogInformation("ProjectService::DeleteProject: start delete user project. " +
                "UserId={userId}, ProjectId={projectId}", request.UserId, request.ProjectId);

            var dbProject = await _dbContext.AudioProjects
                .FirstOrDefaultAsync(p => ((p.UserId == request.UserId) && (p.Id == request.ProjectId)));
            if (dbProject != null)
            {
                _logger.LogInformation("ProjectService::DeleteProject: found project. Id={projectId}, Title={prjTitle}",
                    dbProject.Id, dbProject.Title);
                try
                {
                    var project = AudioProjectFactory.CreateAudioProject(dbProject);

                    _logger.LogInformation("ProjectService::DeleteProject: deleting project. " +
                        "ProjectId={projectId} Title={prjTitle}", project.Id, project.Title);
                    _dbContext.AudioProjects.Remove(dbProject);
                    await _dbContext.SaveChangesAsync();

                    _logger.LogWarning("ProjectService::DeleteProject: deleted project. " +
                        "ProjectId={projectId} Title={prjTitle}", project.Id, project.Title);
                    return new UserProject()
                    {
                        Id = project.Id,
                        ProjectId = project.ProjectId,
                        Title = project.Title,
                        Description = project.Description,
                        CreatedDate = Timestamp.FromDateTime(project.CreatedDate),
                    };
                }
                catch (Exception ex)
                {
                    _logger.LogCritical("ProjectService::DeleteProject: EXCEPTION raised while deleting project. " +
                        "Msg: {exMsg}", ex.Message);
                    throw new RpcException(new Status(StatusCode.Internal, ex.Message, ex));
                }
            }
            else
            {
                _logger.LogError("ProjectService::DeleteProject: can\'t find project. " +
                    "UserId={userId}, ProjeectId={projectId}", request.UserId, request.ProjectId);
                throw new RpcException(new Status(StatusCode.DataLoss, "Can't find project."));
            }
        }
    }
}
