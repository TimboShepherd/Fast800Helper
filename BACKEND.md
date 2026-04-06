# Backend Development Guide

## Project Structure Explained

### Fast800Helper.API
Main ASP.NET Core Web API project that:
- Handles HTTP requests
- Serves the Vue3 frontend from `wwwroot`
- Contains all API controllers
- Manages application startup and configuration

**Key Files:**
- `Program.cs` - Application configuration and startup
- `appsettings.json` - Configuration
- `Controllers/*` - API endpoints

### Fast800Helper.Core
Class library containing domain models:
- **Entities/**: Database entity models
- **Models/**: DTOs and request/response models

This layer has minimal dependencies and can be shared with other projects.

### Fast800Helper.Infrastructure
Class library for data access and external integrations:
- **Data/**: EF Core DbContext and configurations
- **ExternalServices/**: Services for external APIs

## Adding New Features

### Adding a New API Endpoint

1. **Create Entity** (if needed) in `Fast800Helper.Core/Entities/`:
```csharp
public class MyEntity
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int UserAccountId { get; set; }
}
```

2. **Add DbSet** to `Fast800HelperDbContext`:
```csharp
public DbSet<MyEntity> MyEntities { get; set; } = null!;
```

3. **Create DTOs** in `Fast800Helper.Core/Models/`:
```csharp
public class MyEntityDto
{
    public string Name { get; set; } = string.Empty;
}
```

4. **Create Controller** in `Fast800Helper.API/Controllers/`:
```csharp
[ApiController]
[Route("api/[controller]")]
public class MyEntitiesController : ControllerBase
{
    private readonly Fast800HelperDbContext _dbContext;
    
    public MyEntitiesController(Fast800HelperDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    [HttpGet]
    public async Task<ActionResult<List<MyEntityDto>>> GetAll()
    {
        var items = await _dbContext.MyEntities.ToListAsync();
        return Ok(items);
    }
}
```

5. **Create Migration**:
```bash
cd src/Fast800Helper.API
dotnet ef migrations add AddMyEntity
dotnet ef database update
```

6. **Create Frontend API Service** (if needed):
```typescript
export const myEntityService = {
  getAll: () => apiClient.get('/myentities'),
  create: (data: MyEntityDto) => apiClient.post('/myentities', data),
}
```

7. **Create Vue Component** to use the endpoint.

## Database Migrations

### Creating Migrations
```bash
cd src/Fast800Helper.API
dotnet ef migrations add DescriptiveNameHere
```

### Applying Migrations
```bash
dotnet ef database update
```

### Viewing Migration History
```bash
dotnet ef migrations list
```

### Reverting to Previous Migration
```bash
dotnet ef database update PreviousMigrationName
```

### Removing Last Migration (if not applied)
```bash
dotnet ef migrations remove
```

## External API Integration

### Adding New External Service

1. **Create Service Interface** in `Fast800Helper.Infrastructure/ExternalServices/`:
```csharp
public interface IMyExternalService
{
    Task<SomeData> GetDataAsync(string accessToken);
}
```

2. **Implement Service**:
```csharp
public class MyExternalService : IMyExternalService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<MyExternalService> _logger;
    
    public MyExternalService(HttpClient httpClient, ILogger<MyExternalService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }
    
    public async Task<SomeData> GetDataAsync(string accessToken)
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Get, "https://api.example.com/data");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            
            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();
            
            var result = await response.Content.ReadAsAsync<SomeData>();
            _logger.LogInformation("Successfully retrieved data");
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve data");
            throw;
        }
    }
}
```

3. **Register in Program.cs**:
```csharp
builder.Services.AddHttpClient<IMyExternalService, MyExternalService>();
```

4. **Use in Controller**:
```csharp
private readonly IMyExternalService _myService;

[HttpPost("sync")]
public async Task<IActionResult> Sync([FromHeader(Name = "Authorization")] string authHeader)
{
    var accessToken = authHeader.Substring("Bearer ".Length);
    var data = await _myService.GetDataAsync(accessToken);
    // Process data
}
```

## Logging

### Using Serilog
```csharp
_logger.LogInformation("User {UserId} logged in", userId);
_logger.LogWarning("Token refresh failed for user {UserId}", userId);
_logger.LogError(ex, "Database query failed: {Query}", sqlQuery);
```

### Log Levels
- `LogDebug()` - Detailed diagnostic information
- `LogInformation()` - General information
- `LogWarning()` - Warning about potential issues
- `LogError()` - Error that didn't stop application
- `LogCritical()` - Error that may stop application

## Error Handling

### Controller-Level Error Handling
```csharp
[HttpGet("{id}")]
public async Task<ActionResult<MyEntityDto>> GetById(int id)
{
    try
    {
        var entity = await _dbContext.MyEntities.FindAsync(id);
        if (entity == null)
            return NotFound(new { message = "Entity not found" });
            
        return Ok(entity);
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Failed to fetch entity {Id}", id);
        return StatusCode(500, new { message = "Internal server error" });
    }
}
```

### Global Exception Handling (Advanced)
Create middleware in Program.cs or separate file:
```csharp
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (Exception ex)
    {
        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Unhandled exception");
        
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await context.Response.WriteAsJsonAsync(new { message = "Internal server error" });
    }
});
```

## Performance Tips

### Entity Framework Optimization
```csharp
// Bad: N+1 queries
var users = await _dbContext.UserAccounts.ToListAsync();
foreach (var user in users)
{
    var targets = await _dbContext.MacroTargets
        .Where(mt => mt.UserAccountId == user.Id)
        .ToListAsync();
}

// Good: Single query with Include
var users = await _dbContext.UserAccounts
    .Include(u => u.MacroTargets) // This requires foreign key navigation
    .ToListAsync();

// Or better: Single query
var targets = await _dbContext.MacroTargets
    .Where(mt => userIds.Contains(mt.UserAccountId))
    .ToListAsync();
```

### Async Operations
```csharp
// Always use async
var items = await _dbContext.Items.ToListAsync(); // Good
var items = _dbContext.Items.ToList(); // Bad - blocks thread

await Task.Delay(1000); // Good for delays
Thread.Sleep(1000); // Bad - blocks thread
```

## Testing

### Unit Test Example
```csharp
[TestFixture]
public class MyServiceTests
{
    private MyService _service;
    private Mock<IHttpClientFactory> _httpClientMock;
    
    [SetUp]
    public void Setup()
    {
        _httpClientMock = new Mock<IHttpClientFactory>();
        _service = new MyService(_httpClientMock.Object);
    }
    
    [Test]
    public async Task GetData_WithValidToken_ReturnsData()
    {
        // Arrange
        var token = "test-token";
        var expectedData = new SomeData { /* */ };
        
        // Act
        var result = await _service.GetDataAsync(token);
        
        // Assert
        Assert.That(result, Is.EqualTo(expectedData));
    }
}
```

## Deployment Checklist

- [ ] All sensitive data moved to configuration/environment variables
- [ ] Logging configured for production (file output)
- [ ] HTTPS enforced
- [ ] CORS configured appropriately
- [ ] Database backed up
- [ ] Frontend built and placed in wwwroot
- [ ] Migrations verified
- [ ] Tests passing
- [ ] Performance tested with production-like data
