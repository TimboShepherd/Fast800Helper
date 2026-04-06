# Fast 800 Helper

A comprehensive .NET 10 API application with Vue3 frontend that integrates with the Fast 800 app to provide enhanced nutrition tracking, shopping list management, and macro visualization capabilities.

## Project Overview

This application helps users:
- **Authenticate** securely with Fast 800 accounts and manage tokens
- **Sync** nutrition data from Fast 800 to a local SQLite database
- **Track** daily macros with visual progress indicators
- **Plan** shopping lists with estimated nutritional information
- **Manage** macro targets across different time periods
- **Visualize** nutrition trends over weeks and months

## Project Structure

```
Fast800Helper/
├── src/
│   ├── Fast800Helper.API/              # Main ASP.NET Core Web API
│   │   ├── Controllers/                # API endpoints
│   │   ├── wwwroot/                    # Vue3 frontend (built output)
│   │   ├── Program.cs                  # Startup configuration
│   │   ├── appsettings.json
│   │   └── appsettings.Development.json
│   ├── Fast800Helper.Core/             # Domain models and interfaces
│   │   ├── Entities/                   # Database entities
│   │   └── Models/                     # DTOs and response models
│   └── Fast800Helper.Infrastructure/   # EF Core, external services
│       ├── Data/                       # DbContext and EF configuration
│       └── ExternalServices/           # Fast 800 API client, auth service
├── frontend/                           # Vue3 SPA
│   ├── src/
│   │   ├── views/                      # Page components
│   │   ├── stores/                     # Pinia state management
│   │   ├── api/                        # API client configuration
│   │   ├── router/                     # Vue Router configuration
│   │   └── App.vue
│   ├── package.json
│   └── vite.config.ts
├── tests/                              # Unit and integration tests
├── Fast800Helper.sln                   # Solution file
└── README.md
```

## Technology Stack

### Backend
- **.NET 10** - Latest .NET framework
- **ASP.NET Core Web API** - RESTful API
- **Entity Framework Core 9.0** - ORM with SQLite
- **Serilog** - Structured logging
- **HttpClient** - External API integration

### Frontend
- **Vue 3** - Progressive JavaScript framework
- **Vue Router** - Client-side routing
- **Pinia** - State management
- **Vite** - Build tool
- **TypeScript** - Type safety
- **Axios** - HTTP client

### Database
- **SQLite** - Lightweight embedded database

## Getting Started

### Prerequisites
- .NET 10 SDK ([download](https://dotnet.microsoft.com/download/dotnet/10.0))
- Node.js 18+ ([download](https://nodejs.org))
- Visual Studio Code or Visual Studio 2022

### Backend Setup

1. Navigate to the project directory:
```bash
cd Fast800Helper
```

2. Restore NuGet packages:
```bash
dotnet restore
```

3. Create an initial migration (if needed):
```bash
cd src/Fast800Helper.API
dotnet ef migrations add InitialCreate
dotnet ef database update
```

4. (Optional) Update Fast 800 API base URL in `appsettings.json` if different:
```json
{
  "Fast800Api": {
    "BaseUrl": "https://api.fast800.com"
  }
}
```

5. Run the API:
```bash
dotnet run
```

The API will be available at `https://localhost:5001` and `http://localhost:5000`

### Frontend Setup

1. Navigate to the frontend directory:
```bash
cd frontend
```

2. Install dependencies:
```bash
npm install
```

3. Start development server:
```bash
npm run dev
```

The frontend will be available at `http://localhost:5173`

### Building for Production

**Frontend:**
```bash
cd frontend
npm run build
```
This builds the Vue3 app into `src/Fast800Helper.API/wwwroot`

**Full Application:**
```bash
dotnet publish -c Release
```

## API Endpoints

### Authentication
- `POST /api/authentication/login` - Authenticate with Fast 800 credentials
- `POST /api/authentication/refresh` - Refresh access token
- `POST /api/authentication/validate` - Validate current token
- `POST /api/authentication/logout` - Revoke token

### Nutrition
- `GET /api/nutrition/daily/{date}` - Get daily nutrition for a specific date
- `GET /api/nutrition/progress` - Get macro progress for a period
- `POST /api/nutrition/sync` - Sync nutrition data from Fast 800

### Shopping List
- `GET /api/shoppinglist` - Get user's shopping list
- `POST /api/shoppinglist` - Add item to shopping list
- `PUT /api/shoppinglist/{itemId}` - Update shopping list item
- `DELETE /api/shoppinglist/{itemId}` - Delete shopping list item

### Macro Targets
- `GET /api/macrotargets` - Get all macro targets
- `GET /api/macrotargets/active` - Get currently active targets
- `POST /api/macrotargets` - Create new macro targets
- `PUT /api/macrotargets/{targetId}` - Update macro targets
- `DELETE /api/macrotargets/{targetId}` - Delete macro targets

## Configuration

### Database
The default SQLite database location is `fast800helper.db` in the API directory. To change:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=path/to/your/database.db"
  }
}
```

### Fast 800 API Integration
The application authenticates with Fast 800 using credential-based authentication (username/password). Configure the API endpoint in `appsettings.json`:
```json
{
  "Fast800Api": {
    "BaseUrl": "https://api.fast800.com",
    "TokenRefreshThresholdMinutes": 5
  }
}
```
**Note:** No API key is required. Users log in with their Fast 800 account credentials (email/password), which are exchanged for access tokens that are automatically managed and refreshed.

### Logging
Logs are written to:
- Console (development)
- File: `logs/` directory (rolling daily)

Configure in `appsettings.json`:
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.EntityFrameworkCore": "Warning"
    }
  }
}
```

## Authentication Flow

1. User logs in with Fast 800 credentials via frontend
2. API authenticates with Fast 800 API using credentials
3. Access token and refresh token are received
4. Tokens stored securely in browser and database
5. Frontend automatically refreshes token 5 minutes before expiry
6. All API requests include Bearer token in Authorization header

## Token Management Strategy

The application supports two approaches:

### Option 1: Active Token Management (Current)
- Tokens are refreshed automatically before expiration
- Better for active users who use the application regularly
- Shorter token lifetime reduces security risk

### Option 2: Sync and Disconnect (Recommended for Background Tasks)
- User authenticates once, data is synced to SQLite
- Tokens can be discarded after sync
- Application works offline with local data
- Re-authenticate only when syncing is needed

To implement Option 2:
1. Add sync scheduling (e.g., daily at midnight)
2. Implement background job service
3. Refresh tokens only during sync operations

## Development

### Running Tests
```bash
dotnet test
```

### Database Migrations
```bash
# Create new migration
dotnet ef migrations add MigrationName

# Update database
dotnet ef database update

# Revert migration
dotnet ef database update PreviousMigrationName
```

### Code Style
- .NET: Follow Microsoft C# coding standards
- Vue/TypeScript: ESLint and Prettier configured
- Enable formatting on save in VS Code

## Debugging

### Backend
1. Set breakpoints in Visual Studio or VS Code
2. Run with `dotnet run`
3. Use Debug Console for output

### Frontend
1. Open browser DevTools (F12)
2. Vue DevTools extension recommended
3. Network tab to inspect API calls

## Security Considerations

1. **Credentials**: Never commit credentials to git
2. **HTTPS**: Always use HTTPS in production
3. **CORS**: Configure appropriate CORS policies
4. **Token Storage**: Consider using secure storage alternatives
5. **Input Validation**: All inputs are validated server-side
6. **Database**: Use strong passwords, enable encryption

## Troubleshooting

### Database Connection Issues
- Verify SQLite is properly installed
- Check `ConnectionStrings` in appsettings.json
- Ensure write permissions to database directory

### Authentication Failures
- Verify Fast 800 API endpoint is accessible
- Check API credentials in appsettings.json
- Review logs in `logs/` directory

### Frontend Not Loading
- Ensure frontend is built: `npm run build`
- Check wwwroot folder contains built files
- Verify static files middleware in Program.cs

### CORS Issues
- Review CORS policy in Program.cs
- Check request headers match allowed origins
- In development, proxy endpoint is configured in vite.config.ts

## Performance Optimization

1. **Database**: Add indexes on frequently queried columns
2. **API Caching**: Implement caching for frequently accessed data
3. **Frontend**: Use lazy loading for components and routes
4. **Data Sync**: Schedule syncs during off-peak hours

## Deployment

### Docker
Create a Dockerfile for containerized deployment:
```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app
COPY . .
RUN dotnet publish -c Release -o out

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/out .
ENTRYPOINT ["dotnet", "Fast800Helper.API.dll"]
```

### Environment-Specific Configuration
Use `appsettings.{Environment}.json` for environment-specific settings:
- Development: Detailed logging, debug mode
- Staging: Production-like configuration with test data
- Production: Minimal logging, optimizations enabled

## Contributing

1. Create a feature branch from `main`
2. Make changes following coding standards
3. Test thoroughly
4. Submit pull request with description

## License

[Your License Here]

## Support

For issues and questions:
1. Check existing documentation
2. Review logs for error details
3. Create an issue with error reproduction steps

## Future Enhancements

- [ ] Mobile app (React Native or Flutter)
- [ ] Advanced charting and analytics
- [ ] Meal planning recommendations
- [ ] Export data to CSV/PDF
- [ ] Integration with other fitness trackers
- [ ] Offline mode with sync queue
- [ ] Multi-language support
- [ ] Push notifications for sync reminders
