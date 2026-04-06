using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Fast800Helper.Core.Models;
using Fast800Helper.Infrastructure.Data;

namespace Fast800Helper.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ShoppingListController(
    Fast800HelperDbContext dbContext,
    ILogger<ShoppingListController> logger) : ControllerBase
{
    private readonly Fast800HelperDbContext _dbContext = dbContext;
    private readonly ILogger<ShoppingListController> _logger = logger;

    /// <summary>
    /// Get all shopping list items for a user
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<ShoppingListItemDto>>> GetShoppingListItems([FromQuery] int userId)
    {
        try
        {
            var items = await _dbContext.ShoppingListItems
                .Where(i => i.UserAccountId == userId && !i.IsChecked)
                .OrderByDescending(i => i.AddedAt)
                .Select(i => new ShoppingListItemDto
                {
                    Id = i.Id,
                    Name = i.Name,
                    Quantity = i.Quantity,
                    Unit = i.Unit,
                    IsChecked = i.IsChecked,
                    EstimatedCalories = i.EstimatedCalories
                })
                .ToListAsync();

            return Ok(items);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve shopping list");
            return StatusCode(500, new { message = "Failed to retrieve shopping list" });
        }
    }

    /// <summary>
    /// Add item to shopping list
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ShoppingListItemDto>> AddItem([FromQuery] int userId, [FromBody] ShoppingListItemDto itemDto)
    {
        try
        {
            var user = await _dbContext.UserAccounts.FindAsync(userId);
            if (user == null)
                return NotFound(new { message = "User not found" });

            var item = new Core.Entities.ShoppingListItem
            {
                UserAccountId = userId,
                Name = itemDto.Name,
                Quantity = itemDto.Quantity,
                Unit = itemDto.Unit,
                IsChecked = false,
                AddedAt = DateTime.UtcNow,
                EstimatedCalories = itemDto.EstimatedCalories
            };

            _dbContext.ShoppingListItems.Add(item);
            await _dbContext.SaveChangesAsync();

            var responseDto = new ShoppingListItemDto
            {
                Id = item.Id,
                Name = item.Name,
                Quantity = item.Quantity,
                Unit = item.Unit,
                IsChecked = item.IsChecked,
                EstimatedCalories = item.EstimatedCalories
            };

            return CreatedAtAction(nameof(GetShoppingListItems), new { userId }, responseDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to add item to shopping list");
            return StatusCode(500, new { message = "Failed to add item" });
        }
    }

    /// <summary>
    /// Update shopping list item
    /// </summary>
    [HttpPut("{itemId}")]
    public async Task<IActionResult> UpdateItem(int itemId, [FromQuery] int userId, [FromBody] ShoppingListItemDto itemDto)
    {
        try
        {
            var item = await _dbContext.ShoppingListItems
                .FirstOrDefaultAsync(i => i.Id == itemId && i.UserAccountId == userId);

            if (item == null)
                return NotFound(new { message = "Item not found" });

            item.Name = itemDto.Name;
            item.Quantity = itemDto.Quantity;
            item.Unit = itemDto.Unit;
            item.IsChecked = itemDto.IsChecked;
            item.EstimatedCalories = itemDto.EstimatedCalories;

            if (itemDto.IsChecked && item.CompletedAt == null)
                item.CompletedAt = DateTime.UtcNow;

            await _dbContext.SaveChangesAsync();
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update shopping list item");
            return StatusCode(500, new { message = "Failed to update item" });
        }
    }

    /// <summary>
    /// Delete shopping list item
    /// </summary>
    [HttpDelete("{itemId}")]
    public async Task<IActionResult> DeleteItem(int itemId, [FromQuery] int userId)
    {
        try
        {
            var item = await _dbContext.ShoppingListItems
                .FirstOrDefaultAsync(i => i.Id == itemId && i.UserAccountId == userId);

            if (item == null)
                return NotFound(new { message = "Item not found" });

            _dbContext.ShoppingListItems.Remove(item);
            await _dbContext.SaveChangesAsync();

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete shopping list item");
            return StatusCode(500, new { message = "Failed to delete item" });
        }
    }
}
