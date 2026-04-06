namespace Fast800Helper.Core.Models;

/// <summary>
/// DTO for authentication credentials
/// </summary>
public class LoginRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

/// <summary>
/// DTO for authentication response
/// </summary>
public class AuthenticationResponse
{
    public string AccessToken { get; set; } = string.Empty;
    public string? RefreshToken { get; set; }
    public DateTime ExpiresAt { get; set; }
}

/// <summary>
/// DTO for daily nutrition summary
/// </summary>
public class DailyNutritionSummary
{
    public DateTime Date { get; set; }
    public decimal Calories { get; set; }
    public decimal Protein { get; set; }
    public decimal Carbohydrates { get; set; }
    public decimal Fat { get; set; }
    public decimal Fiber { get; set; }
}

/// <summary>
/// DTO for macro progress over a period
/// </summary>
public class MacroProgress
{
    public decimal AverageCalories { get; set; }
    public decimal AverageProtein { get; set; }
    public decimal AverageCarbohydrates { get; set; }
    public decimal AverageFat { get; set; }
    public decimal CaloriesVsTarget { get; set; }
    public decimal ProteinVsTarget { get; set; }
    public List<DailyNutritionSummary> DailyData { get; set; } = new();
}

/// <summary>
/// DTO for shopping list item
/// </summary>
public class ShoppingListItemDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;
    public bool IsChecked { get; set; }
    public decimal? EstimatedCalories { get; set; }
}

/// <summary>
/// DTO for macro targets
/// </summary>
public class MacroTargetDto
{
    public decimal DailyCalories { get; set; }
    public decimal DailyProtein { get; set; }
    public decimal DailyCarbohydrates { get; set; }
    public decimal DailyFat { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}
