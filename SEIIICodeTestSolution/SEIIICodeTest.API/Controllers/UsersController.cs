using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using SEIIICodeTest.API.Application.Services.Contracts;
using SEIIICodeTest.API.Domain.Models;

namespace SEIIICodeTest.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController(
        IUserService userService, 
        ILogger<UsersController> logger, 
        IValidator<User> userValidator, 
        IValidator<Project> projectValidator) : ControllerBase
    {
        private readonly IUserService _userService = userService ?? throw new ArgumentNullException(nameof(userService));
        private readonly ILogger<UsersController> _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        private readonly IValidator<User> _userValidator = userValidator ?? throw new ArgumentNullException(nameof(userValidator));
        private readonly IValidator<Project> _projectValidator = projectValidator ?? throw new ArgumentNullException(nameof(projectValidator));

        [HttpGet("{id:guid}", Name = "GetUserByIdAsync")]
        [ProducesResponseType(typeof(User), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            _logger.LogInformation("Retrieving User with Id {Id}", id);

            User? result = await _userService.GetByIdAsync(id);

            if (result is null)
            {
                _logger.LogWarning("User with Id {Id} not found", id);
                return NotFound();
            }

            _logger.LogInformation("Retrieved User with Id {Id}", id);
            return Ok(result);
        }

        [HttpPost("{id:guid}/projects")]
        [ProducesResponseType(typeof(Project), StatusCodes.Status201Created)]
        public async Task<IActionResult> AddProjectAsync(Guid id, [FromBody] Project project)
        {
            _logger.LogInformation("Adding Project to User with Id {Id}", id);

            var validationResult = await _projectValidator.ValidateAsync(project);

            if(!validationResult.IsValid)
            {
                _logger.LogWarning("Validation failed for Project");
                return BadRequest(validationResult.Errors);
            }

          
            var added = await _userService.AddProjectAsync(id, project);
            if (!added)
            {
                _logger.LogWarning("User with Id {Id} not found", id);
                return NotFound();
            }

            _logger.LogInformation("Added Project with Id {ProjectId} to User with Id {UserId}", project.ProjectId, id);

            return CreatedAtRoute(" ", new { id }, project);
        }

        [HttpPost]
        [ProducesResponseType(typeof(User), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateUserAsync([FromBody] User user)
        {
            _logger.LogInformation("Creating new User");

            var validationResult = await _userValidator.ValidateAsync(user);
            if (!validationResult.IsValid)
            {
                _logger.LogWarning("Validation failed for User");
                return BadRequest(validationResult.Errors);
            }

            var created = await _userService.CreateAsync(user);

            _logger.LogInformation("Created User with Id {Id}", created.Id);

            return CreatedAtRoute("GetUserByIdAsync", new { id = created.Id }, created);
        }

        [HttpDelete("{id:guid}/sites/{siteId:guid}")]
        public async Task<IActionResult> DeleteSiteAsync(Guid id, Guid siteId)
        {
            _logger.LogInformation("Removing Site with Id {SiteId} from User with Id {UserId}", siteId, id);
            var removed = await _userService.RemoveSiteAsync(id, siteId);
            if (!removed)
            {
                _logger.LogWarning("User with Id {UserId} or Site with Id {SiteId} not found", id, siteId);
                return NotFound();
            }

            _logger.LogInformation("Removed Site with Id {SiteId} from User with Id {UserId}", siteId, id);
            return NoContent();
        }
    }
}
