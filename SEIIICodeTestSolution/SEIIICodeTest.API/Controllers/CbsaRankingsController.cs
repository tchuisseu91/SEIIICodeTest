using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using SEIIICodeTest.API.Application.Services.Contracts;
using SEIIICodeTest.API.Domain.Models;

namespace SEIIICodeTest.API.Controllers
{   
    [Route("api/[controller]")]
    [ApiController]
    public class CbsaRankingsController(ICbsaRankingService service, IValidator<CbsaRanking> validator, ILogger<CbsaRankingsController> logger) : ControllerBase
    {
        private readonly ICbsaRankingService _service = service ?? throw new ArgumentNullException(nameof(service));
        private readonly IValidator<CbsaRanking> _validator = validator ?? throw new ArgumentNullException(nameof(validator));
        private readonly ILogger<CbsaRankingsController> _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        [HttpGet("{id:guid}", Name = "GetByIdAsync")]
        [ProducesResponseType(typeof(CbsaRanking), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetByIdAsync(Guid id) 
        { 
            _logger.LogInformation("Retrieving CBSA Ranking with Id {Id}", id); 

            CbsaRanking? result = await _service.GetByIdAsync(id); 
            
            if (result is null) 
            {
                _logger.LogWarning("CBSA Ranking with Id {Id} not found", id); 
                return NotFound(); 
            } 
            
            _logger.LogInformation("Retrieved CBSA Ranking with Id {Id}", id);
            return Ok(result); 
        }

        [HttpPost] 
        [ProducesResponseType(typeof(CbsaRanking), StatusCodes.Status201Created)]
        public async Task<IActionResult> CreateAsync([FromBody] CbsaRanking ranking) 
        { 
            _logger.LogInformation("Attempting to create a new CBSA Ranking"); 
            
            var validationResult = _validator.Validate(ranking); 
            
            if (!validationResult.IsValid) 
            {
                _logger.LogWarning("Validation failed for CBSA Ranking"); 
                return BadRequest(validationResult.Errors); 
            }
            
            var created = await _service.CreateAsync(ranking); 
            
            _logger.LogInformation("Created CBSA Ranking with Id {Id}", created.Id);

            return CreatedAtRoute("GetByIdAsync", new { id = created.Id }, created);
        }

        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(CbsaRanking), StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] CbsaRanking ranking) 
        { 
            _logger.LogInformation("Updating CBSA Ranking with Id {Id}", id); 
            var validation = _validator.Validate(ranking); 
            
            if (!validation.IsValid) 
            { 
                _logger.LogWarning("Validation failed for CBSA Ranking update"); 
                return BadRequest(validation.Errors); 
            } 

            var updated = await _service.UpdateAsync(id, ranking); 

            if (updated is null) 
            { 
                _logger.LogWarning("CBSA Ranking with Id {Id} not found", id); 
                return NotFound(); 
            } 
            
            _logger.LogInformation("Successfully updated CBSA Ranking with Id {Id}", id);
            return Ok(updated); 
        }

        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> DeleteAsync(Guid id) 
        { 
            _logger.LogInformation("Attempting to delete CBSA Ranking with Id {Id}", id); 
            var deleted = await _service.DeleteAsync(id); 

            if (!deleted) 
            { 
                _logger.LogWarning("CBSA Ranking with Id {Id} not found", id);
                return NotFound(); 
            } 
            
            _logger.LogInformation("Successfully deleted CBSA Ranking with Id {Id}", id); 

            return NoContent(); 
        }

        [HttpGet("total-yoy-change")]
        [ProducesResponseType(typeof(long), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetTotalYoyChangeAsync() 
        { 
            _logger.LogInformation("Calculating total YoY change across all CBSAs"); 
            var total = await _service.GetTotalYoyChangeAsync();

            return Ok(new { totalYoyChange = total });
        }

        [HttpGet("average-yoy-change")]
        [ProducesResponseType(typeof(double), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAverageYoyChangeAsync() 
        { 
            _logger.LogInformation("Calculating average YoY change across all CBSAs"); 

            var average = await _service.GetAverageYoyChangeAsync(); 
            
            return Ok(new { averageYoyChange = average }); 
        }
    }
}
