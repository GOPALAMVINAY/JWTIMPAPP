using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace JWTIMPAPP.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ValidateTokenController : ControllerBase
    {
        private readonly ILogger<ValidateTokenController> _logger;

        public ValidateTokenController(ILogger<ValidateTokenController> logger)
        {
            _logger = logger;
        }

        [AllowAnonymous]
        [HttpGet]
        [Route("PublicApi")]
        public ActionResult publicapi()
        {
            _logger.LogTrace("Trace Log: Request started");

            // Debug Level
            _logger.LogDebug("Debug Log: Debugging public API");

            // Information Level
            _logger.LogInformation("Information Log: Public API called");

            // Warning Level
            _logger.LogWarning("Warning Log: This is sample warning");

            // Error Level
            _logger.LogError("Error Log: Sample error message");

            // Critical Level
            _logger.LogCritical("Critical Log: Critical issue example");
            //    int result = 0;
            //    _logger.LogInformation("this is all about log");
            //    _logger.LogInformation("this is all abt i value"+i);
            //    _logger.LogInformation("this is all about j value"+j);
            //    result = i / j;
            //    _logger.LogInformation("the division is " + result);
            return Ok("this is public api");
        }

        [Authorize(Policy = "UserPolicy")]
        [HttpGet]
        [Route("userapi")]
        public ActionResult userapi()
        {
            return Ok("this is user api");
            
        }

        [Authorize(Policy = "AdminPolicy")]
        [HttpGet]
        [Route("adminapi")]
        public ActionResult adminapi()
        {
            return Ok("this is admin api");
        }
    }
}
