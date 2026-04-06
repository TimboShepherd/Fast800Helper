using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Fast800Helper.Core.Models;
using Fast800Helper.Infrastructure.Data;
using Fast800Helper.Infrastructure.ExternalServices;

namespace Fast800Helper.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NutritionController(
    IFast800ApiService fast800ApiService,
    Fast800HelperDbContext dbContext,
    ILogger<NutritionController> logger) : ControllerBase
{
    private readonly IFast800ApiService _fast800ApiService = fast800ApiService;
    private readonly Fast800HelperDbContext _dbContext = dbContext;
    private readonly ILogger<NutritionController> _logger = logger;

    /// <summary>
    /// Get daily nutrition summary for a specific date
    /// </summary>
    [HttpGet("daily/{date:datetime}")]
    public async Task<ActionResult<DailyNutritionSummary>> GetDailyNutrition(
        DateTime date,
        [FromQuery] int userId)
    {
        try
        {
            var nutrition = await _dbContext.DailyNutritions
                .Where(n => n.UserAccountId == userId && n.Date.Date == date.Date)
                .FirstOrDefaultAsync();

            if (nutrition == null)
                return NotFound(new { message = "No nutrition data found for this date" });

            return Ok(new DailyNutritionSummary
            {
                Date = nutrition.Date,
                Calories = nutrition.Calories,
                Protein = nutrition.Protein,
                Carbohydrates = nutrition.Carbohydrates,
                Fat = nutrition.Fat,
                Fiber = nutrition.Fiber
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve daily nutrition for date: {Date}", date);
            return StatusCode(500, new { message = "Failed to retrieve nutrition data" });
        }
    }

    /// <summary>
    /// Get macro progress for a week or month
    /// </summary>
    [HttpGet("progress")]
    public async Task<ActionResult<MacroProgress>> GetMacroProgress(
        [FromQuery] int userId,
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate)
    {
        try
        {
            var nutritionData = await _dbContext.DailyNutritions
                .Where(n => n.UserAccountId == userId &&
                           n.Date.Date >= startDate.Date &&
                           n.Date.Date <= endDate.Date)
                .OrderBy(n => n.Date)
                .ToListAsync();

            if (!nutritionData.Any())
                return NotFound(new { message = "No nutrition data found for this period" });

            var macroTarget = await _dbContext.MacroTargets
                .Where(mt => mt.UserAccountId == userId &&
                            mt.StartDate.Date <= endDate.Date &&
                            mt.EndDate.Date >= startDate.Date)
                .FirstOrDefaultAsync();

            var dailyData = nutritionData.Select(n => new DailyNutritionSummary
            {
                Date = n.Date,
                Calories = n.Calories,
                Protein = n.Protein,
                Carbohydrates = n.Carbohydrates,
                Fat = n.Fat,
                Fiber = n.Fiber
            }).ToList();

            var progress = new MacroProgress
            {
                AverageCalories = nutritionData.Average(n => n.Calories),
                AverageProtein = nutritionData.Average(n => n.Protein),
                AverageCarbohydrates = nutritionData.Average(n => n.Carbohydrates),
                AverageFat = nutritionData.Average(n => n.Fat),
                CaloriesVsTarget = macroTarget != null ? nutritionData.Average(n => n.Calories) - macroTarget.DailyCalories : 0,
                ProteinVsTarget = macroTarget != null ? nutritionData.Average(n => n.Protein) - macroTarget.DailyProtein : 0,
                DailyData = dailyData
            };

            return Ok(progress);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve macro progress");
            return StatusCode(500, new { message = "Failed to retrieve progress data" });
        }
    }

    /// <summary>
    /// Sync nutrition data from Fast 800 API to local database
    /// </summary>
    [HttpPost("sync")]
    public async Task<IActionResult> SyncNutritionData(
        [FromQuery] int userId,
        [FromHeader(Name = "Authorization")] string authHeader)
    {
        try
        {
            if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
                return Unauthorized(new { message = "Missing or invalid authorization header" });

            var accessToken = authHeader.Substring("Bearer ".Length);

            var user = await _dbContext.UserAccounts.FindAsync(userId);
            if (user == null)
                return NotFound(new { message = "User not found" });

            // Fetch data for last 30 days
            var endDate = DateTime.UtcNow;
            var startDate = endDate.AddDays(-30);

            var fast800Data = await _fast800ApiService.GetDailyDataRangeAsync(accessToken, startDate, endDate);

            foreach (var dayData in fast800Data)
            {
                var existing = await _dbContext.DailyNutritions
                    .FirstOrDefaultAsync(n => n.UserAccountId == userId && n.Date.Date == dayData.Date.Date);

                if (existing == null)
                {
                    _dbContext.DailyNutritions.Add(new Core.Entities.DailyNutrition
                    {
                        UserAccountId = userId,
                        Date = dayData.Date,
                        Calories = dayData.Calories,
                        Protein = dayData.Protein,
                        Carbohydrates = dayData.Carbohydrates,
                        Fat = dayData.Fat,
                        Fiber = dayData.Fiber,
                        RawJsonData = System.Text.Json.JsonSerializer.Serialize(dayData),
                        SyncedAt = DateTime.UtcNow
                    });
                }
                else
                {
                    existing.Calories = dayData.Calories;
                    existing.Protein = dayData.Protein;
                    existing.Carbohydrates = dayData.Carbohydrates;
                    existing.Fat = dayData.Fat;
                    existing.Fiber = dayData.Fiber;
                    existing.RawJsonData = System.Text.Json.JsonSerializer.Serialize(dayData);
                    existing.SyncedAt = DateTime.UtcNow;
                }
            }

            user.LastSyncedAt = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync();

            return Ok(new { message = "Nutrition data synced successfully", recordsUpdated = fast800Data.Count });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to sync nutrition data");
            return StatusCode(500, new { message = "Failed to sync nutrition data" });
        }
    }
}
