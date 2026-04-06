using Microsoft.EntityFrameworkCore;
using Serilog;
using Fast800Helper.Infrastructure.Data;
using Fast800Helper.Infrastructure.ExternalServices;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .WriteTo.Console()
    .WriteTo.File("logs/app-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure SQLite Database
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<Fast800HelperDbContext>(options =>
    options.UseSqlite(connectionString, b => b.MigrationsAssembly("Fast800Helper.API"))
);

// Register External Services
builder.Services.AddHttpClient<IFast800ApiService, Fast800ApiService>();
builder.Services.AddHttpClient<IAuthenticationService, Fast800AuthenticationService>();

// Add CORS policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowVueApp", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Migrate database on startup
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<Fast800HelperDbContext>();
    dbContext.Database.Migrate();
}

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowVueApp");
app.UseAuthorization();

// Serve Vue3 frontend from wwwroot
app.UseStaticFiles();
app.MapControllers();

// Fallback to index.html for Vue Router
app.MapFallbackToFile("index.html");

try
{
    Log.Information("Starting application");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
