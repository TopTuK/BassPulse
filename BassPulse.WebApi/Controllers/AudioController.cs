using BassPulse.WebApi.Services.Audio;
using BassPulse.WebApi.Services.Project;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BassPulse.WebApi.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class AudioController : ControllerBase
    {
        private readonly ILogger<AudioController> _logger;
        private readonly IAudioService _audioService;

        public AudioController(ILogger<AudioController> logger, IAudioService audioService)
        {
            _logger = logger;

            _audioService = audioService;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetBassStem(int projectId)
        {
            var userId = HttpContext.Items["UserId"]?.ToString();
            _logger.LogInformation("AudioController::GetBassStem: get bass stem. " +
                "UserId={userId}, ProjectId={projectId}", userId, projectId);

            if (userId == null)
            {
                _logger.LogError("AudioController::GetBassStem: userId is null");
                return BadRequest();
            }

            try
            {
                var uId = int.Parse(userId);
                var bassStemState = await _audioService.GetBassStemAsync(uId, projectId);

                _logger.LogInformation("AudioController::GetBassStem: return bass stem state. " +
                    "ProjectId={projectId} StemState={stemState}", projectId, bassStemState.State);
                return new JsonResult(bassStemState);
            }
            catch (Exception ex)
            {
                _logger.LogCritical("AudioController::GetBassStem: exception raised. Msg: {exMsg} " +
                    "UserId={userId}, ProjectId={projectId}", ex.Message, userId, projectId);
                return BadRequest();
            }
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> ExtractBassStem(int projectId)
        {
            var userId = HttpContext.Items["UserId"]?.ToString();
            _logger.LogInformation("AudioController::ExtractBassLine: start extract bass line." +
                "UserId={userId}, ProjectId={projectId}", userId, projectId);

            if (userId == null)
            {
                _logger.LogError("AudioController::ExtractBassLine: userId is null");
                return BadRequest();
            }

            try
            {
                var uId = int.Parse(userId);

                _logger.LogInformation("AudioController::ExtractBassLine: start extracting bass stem." +
                    "UserId={userId} ProjectId={projectId}", userId, projectId);
                var taskId = await _audioService.ExtractBassStemAsync(uId, projectId);

                _logger.LogInformation("AudioController::ExtractBassLine: start extracting bass stem." +
                    "ProjectId={projectId} TaskId={taskId}", projectId, taskId);
                return new JsonResult(taskId);
            }
            catch (Exception ex)
            {
                _logger.LogCritical("AudioController::ExtractBassLine: exception raised. Msg: {exMsg} " +
                    "UserId={userId}, ProjectId={projectId}", ex.Message, userId, projectId);
                return BadRequest();
            }
        }
    }
}
