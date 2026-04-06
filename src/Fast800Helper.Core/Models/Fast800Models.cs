namespace Fast800Helper.Core.Models;

/// <summary>
/// Fast 800 API response for user profile
/// </summary>
public class Fast800UserProfile
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
}

/// <summary>
/// Fast 800 API response for daily nutrition data
/// </summary>
public class Fast800DailyData
{
    public DateTime Date { get; set; }
    public decimal Calories { get; set; }
    public decimal Protein { get; set; }
    public decimal Carbohydrates { get; set; }
    public decimal Fat { get; set; }
    public decimal Fiber { get; set; }
    public List<Fast800FoodEntry>? Foods { get; set; }
}

/// <summary>
/// Fast 800 API response for food entry
/// </summary>
public class Fast800FoodEntry
{
    public string Name { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;
    public decimal Calories { get; set; }
    public decimal Protein { get; set; }
    public decimal Carbohydrates { get; set; }
    public decimal Fat { get; set; }
}
