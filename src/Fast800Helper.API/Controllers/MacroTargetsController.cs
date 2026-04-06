using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Fast800Helper.Core.Models;
using Fast800Helper.Infrastructure.Data;

namespace Fast800Helper.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MacroTargetsController(
    Fast800HelperDbContext dbContext,
    ILogger<MacroTargetsController> logger) : ControllerBase
{
    private readonly Fast800HelperDbContext _dbContext = dbContext;
    private readonly ILogger<MacroTargetsController> _logger = logger;

    /// <summary>
    /// Get active macro targets for a user
    /// </summary>
    [HttpGet("active")]
    public async Task<ActionResult<MacroTargetDto>> GetActiveTargets([FromQuery] int userId)
    {
        try
        {
            var today = DateTime.UtcNow.Date;
            var target = await _dbContext.MacroTargets
                .Where(mt => mt.UserAccountId == userId &&
                            mt.StartDate.Date <= today &&
                            mt.EndDate.Date >= today)
                .FirstOrDefaultAsync();

            if (target == null)
                return NotFound(new { message = "No active macro targets found" });

            var dto = new MacroTargetDto
            {
                DailyCalories = target.DailyCalories,
                DailyProtein = target.DailyProtein,
                DailyCarbohydrates = target.DailyCarbohydrates,
                DailyFat = target.DailyFat,
                StartDate = target.StartDate,
                EndDate = target.EndDate
            };

            return Ok(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve macro targets");
            return StatusCode(500, new { message = "Failed to retrieve macro targets" });
        }
    }

    /// <summary>
    /// Get all macro targets for a user
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<MacroTargetDto>>> GetAllTargets([FromQuery] int userId)
    {
        try
        {
            var targets = await _dbContext.MacroTargets
                .Where(mt => mt.UserAccountId == userId)
                .OrderByDescending(mt => mt.StartDate)
                .Select(mt => new MacroTargetDto
                {
                    DailyCalories = mt.DailyCalories,
                    DailyProtein = mt.DailyProtein,
                    DailyCarbohydrates = mt.DailyCarbohydrates,
                    DailyFat = mt.DailyFat,
                    StartDate = mt.StartDate,
                    EndDate = mt.EndDate
                })
                .ToListAsync();

            return Ok(targets);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve macro targets");
            return StatusCode(500, new { message = "Failed to retrieve macro targets" });
        }
    }

    /// <summary>
    /// Create new macro targets
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<MacroTargetDto>> CreateTarget([FromQuery] int userId, [FromBody] MacroTargetDto targetDto)
    {
        try
        {
            var user = await _dbContext.UserAccounts.FindAsync(userId);
            if (user == null)
                return NotFound(new { message = "User not found" });

            // Check for overlapping targets
            var overlap = await _dbContext.MacroTargets
                .Where(mt => mt.UserAccountId == userId &&
                            mt.StartDate.Date < targetDto.EndDate.Date &&
                            mt.EndDate.Date > targetDto.StartDate.Date)
                .FirstOrDefaultAsync();

            if (overlap != null)
                return BadRequest(new { message = "Macro targets cannot overlap with existing targets" });

            var target = new Core.Entities.MacroTarget
            {
                UserAccountId = userId,
                StartDate = targetDto.StartDate,
                EndDate = targetDto.EndDate,
                DailyCalories = targetDto.DailyCalories,
                DailyProtein = targetDto.DailyProtein,
                DailyCarbohydrates = targetDto.DailyCarbohydrates,
                DailyFat = targetDto.DailyFat
            };

            _dbContext.MacroTargets.Add(target);
            await _dbContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAllTargets), new { userId }, targetDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create macro targets");
            return StatusCode(500, new { message = "Failed to create macro targets" });
        }
    }

    /// <summary>
    /// Update macro targets
    /// </summary>
    [HttpPut("{targetId}")]
    public async Task<IActionResult> UpdateTarget(int targetId, [FromQuery] int userId, [FromBody] MacroTargetDto targetDto)
    {
        try
        {
            var target = await _dbContext.MacroTargets
                .FirstOrDefaultAsync(mt => mt.Id == targetId && mt.UserAccountId == userId);

            if (target == null)
                return NotFound(new { message = "Target not found" });

            target.DailyCalories = targetDto.DailyCalories;
            target.DailyProtein = targetDto.DailyProtein;
            target.DailyCarbohydrates = targetDto.DailyCarbohydrates;
            target.DailyFat = targetDto.DailyFat;
            target.StartDate = targetDto.StartDate;
            target.EndDate = targetDto.EndDate;

            await _dbContext.SaveChangesAsync();
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update macro targets");
            return StatusCode(500, new { message = "Failed to update macro targets" });
        }
    }

    /// <summary>
    /// Delete macro targets
    /// </summary>
    [HttpDelete("{targetId}")]
    public async Task<IActionResult> DeleteTarget(int targetId, [FromQuery] int userId)
    {
        try
        {
            var target = await _dbContext.MacroTargets
                .FirstOrDefaultAsync(mt => mt.Id == targetId && mt.UserAccountId == userId);

            if (target == null)
                return NotFound(new { message = "Target not found" });

            _dbContext.MacroTargets.Remove(target);
            await _dbContext.SaveChangesAsync();

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete macro targets");
            return StatusCode(500, new { message = "Failed to delete macro targets" });
        }
    }
}
