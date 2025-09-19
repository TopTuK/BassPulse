using BassPulse.WebApi.Services.Project;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BassPulse.WebApi.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class ProjectController : ControllerBase
    {
        private readonly ILogger<ProjectController> _logger;
        private readonly IProjectService _projectService;

        public ProjectController(ILogger<ProjectController> logger, IProjectService projectService)
        {
            _logger = logger;
            _projectService = projectService;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetProjects()
        {
            var userId = HttpContext.Items["UserId"]?.ToString();
            _logger.LogInformation("ProjectController::GetProjects: call. UserId={usrId}", userId);

            if (userId == null)
            {
                _logger.LogError("ProjectController::GetProjects: userId is null");
                return BadRequest();
            }

            try
            {
                var uId = int.Parse(userId);
                _logger.LogInformation("ProjectController::GetProjects: start get user projects. " +
                    "UserId={usedId}", uId);
                
                var projects = await _projectService.GetUserProjectsAsync(uId);
                _logger.LogInformation("ProjectController::GetProjects: for UserId={userId} gor {prjCount} projects",
                    userId, projects.Count());

                return new JsonResult(projects);
            }
            catch
            {
                _logger.LogCritical("ProjectController::GetProjects: exception raised");
                return BadRequest("Bad call");
            }
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetProjectById(int projectId)
        {
            var userId = HttpContext.Items["UserId"]?.ToString();
            _logger.LogInformation("ProjectController::GetProjectById: call. UserId={usrId} ProjectId={projectId}",
                userId, projectId);

            if (userId == null)
            {
                _logger.LogError("ProjectController::GetProjectById: userId is null");
                return BadRequest();
            }

            try
            {
                var uId = int.Parse(userId);
                var projectMeta = await _projectService.GetUserProjectAsync(uId, projectId);

                if (projectMeta == null)
                {
                    _logger.LogWarning("ProjectController::GetProjectById: can\'t find project. " +
                        "UserId={userId} ProjectId={projectId}", uId, projectId);
                    return NotFound();
                }

                _logger.LogInformation("ProjectController::GetProjectById: return project. " +
                    "UserId={userId} ProjectId={projectId}, ProjectTitle={projectName}",
                    uId, projectMeta.Project.Id, projectMeta.Project.Title);
                return new JsonResult(projectMeta);
            }
            catch (Exception ex)
            {
                _logger.LogCritical("ProjectController::GetProject: exception raised. Msg: {exMsg} " +
                    "UserId={userId}, ProjectId={projectId}", ex.Message, userId, projectId);
                return BadRequest(ex);
            }
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetProjectSourceAudio(int projectId)
        {
            var userId = HttpContext.Items["UserId"]?.ToString();
            _logger.LogInformation("ProjectController::GetProjectAudioById: call. UserId={usrId} ProjectId={projectId}",
                userId, projectId);

            if (userId == null)
            {
                _logger.LogError("ProjectController::GetProjectAudioById: userId is null");
                return BadRequest();
            }

            try
            {
                var uId = int.Parse(userId);
                var sourceAudio = await _projectService.GetProjectSourceAudioAsync(uId, projectId);

                _logger.LogInformation("ProjectController::GetProjectAudioById: for return source audio fro project. " +
                    "ProjectId={projectId}, FileName={fileName}, HasStem={hasStem}, HasTab={hasTab}",
                    sourceAudio.Id, sourceAudio.FileName, sourceAudio.HasStem, sourceAudio.HasTab);
                return new JsonResult(sourceAudio);
            }
            catch (Exception ex)
            {
                _logger.LogCritical("ProjectController::GetProjectAudioById: exception raised. Msg: {exMsg} " +
                    "UserId={userId}, ProjectId={projectId}", ex.Message, userId, projectId);
                return BadRequest(ex);
            }
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateProject()
        {
            var userId = HttpContext.Items["UserId"]?.ToString();
            _logger.LogInformation("ProjectController::CreateProject: call. UserId={usrId}", userId);

            if (userId == null)
            {
                _logger.LogError("ProjectController::CreateProject: userId is null");
                return BadRequest();
            }

            try
            {
                var uId = int.Parse(userId);
                var form = await Request.ReadFormAsync();

                if ((!form.ContainsKey("title")) || (string.IsNullOrEmpty(form["title"])))
                {
                    _logger.LogError("ProjectController::CreateProject: request doesn\'t contains title. " +
                        "UserId={usrId}", userId);
                    return BadRequest("Wrong arguments");
                }

                var title = form["title"].ToString();
                var description = form.ContainsKey("title") ? form["description"].ToString() : "";
                var file = form.Files.GetFile("file");

                if ((file == null) || (file.Length == 0))
                {
                    _logger.LogError("ProjectController::CreateProject: file is null or empty. " +
                        "UserId={usrId}", userId);
                    return BadRequest();
                }

                _logger.LogInformation("ProjectController::CreateProject: START creating new project. " +
                    "UserId={userId}, Title={title}, FileName={fileName}",
                    uId, title, file.FileName);
                var userProject = await _projectService.CreateProjectAsync(uId, title, description, file);

                _logger.LogInformation("ProjectController::CreateProject: END creating new project." +
                    "UserId={userId}, ProjectId={prjId}, GrainId={grainId}, Title={title}",
                    uId, userProject.Id, userProject.ProjectId, userProject.Title);
                return new JsonResult(userProject);
            }
            catch (Exception ex)
            {
                _logger.LogCritical("ProjectController::CreateProject: exception raised. Msg: {exMsg}", ex.Message);
                return BadRequest(ex);
            }
        }

        [HttpDelete]
        [Authorize]
        public async Task<IActionResult> DeleteProject(int projectId)
        {
            var userId = HttpContext.Items["UserId"]?.ToString();
            _logger.LogInformation("ProjectController::DeleteProject: call. UserId={usrId}", userId);

            if (userId == null)
            {
                _logger.LogError("ProjectController::DeleteProject: userId is null");
                return BadRequest();
            }

            try
            {
                var uId = int.Parse(userId);
                _logger.LogInformation("ProjectController::DeleteProject: start deleting user project. " +
                    "UserId={userId}, ProjectId={projectId}", uId, projectId);
                var project = await _projectService.DeleteProjectAsync(uId, projectId);

                _logger.LogInformation("ProjectController::DeleteProject: deleted project. " +
                    "Id={projectId} Title={projectTitle}", project.Id, project.Title);
                return new JsonResult(project);
            }
            catch (Exception ex)
            {
                _logger.LogError("ProjectController::DeleteProject: can\'t delete user project. Msg: {exMsg} " +
                    "UserId={userId}, ProjectId={projectId}", ex.Message, userId, projectId);
                return BadRequest("Can't delete user project");
            }
        }
    }
}
