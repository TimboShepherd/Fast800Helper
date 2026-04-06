namespace Fast800Helper.Core.Entities;

/// <summary>
/// Represents authentication token information for Fast 800 API access
/// </summary>
public class AuthenticationToken
{
    public int Id { get; set; }
    public string AccessToken { get; set; } = string.Empty;
    public string? RefreshToken { get; set; }
    public DateTime IssuedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public bool IsExpired => DateTime.UtcNow >= ExpiresAt;
}

/// <summary>
/// Represents a user account storing Fast 800 credentials
/// </summary>
public class UserAccount
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? LastSyncedAt { get; set; }
    public int AuthenticationTokenId { get; set; }
}

/// <summary>
/// Represents daily nutrition data from Fast 800
/// </summary>
public class DailyNutrition
{
    public int Id { get; set; }
    public int UserAccountId { get; set; }
    public DateTime Date { get; set; }
    public decimal Calories { get; set; }
    public decimal Protein { get; set; }
    public decimal Carbohydrates { get; set; }
    public decimal Fat { get; set; }
    public decimal Fiber { get; set; }
    public string RawJsonData { get; set; } = string.Empty;
    public DateTime SyncedAt { get; set; }

    public UserAccount? UserAccount { get; set; }
}

/// <summary>
/// Represents a food item in a grocery shopping list
/// </summary>
public class ShoppingListItem
{
    public int Id { get; set; }
    public int UserAccountId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;
    public bool IsChecked { get; set; }
    public DateTime AddedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public decimal? EstimatedCalories { get; set; }
    public decimal? EstimatedProtein { get; set; }

    public UserAccount? UserAccount { get; set; }
}

/// <summary>
/// Represents macro targets for a specific period
/// </summary>
public class MacroTarget
{
    public int Id { get; set; }
    public int UserAccountId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal DailyCalories { get; set; }
    public decimal DailyProtein { get; set; }
    public decimal DailyCarbohydrates { get; set; }
    public decimal DailyFat { get; set; }

    public UserAccount? UserAccount { get; set; }
}
