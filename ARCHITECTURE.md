## Architecture Overview

### Clean Architecture Pattern

This project follows Clean Architecture principles with clear separation of concerns:

```
Domain Layer (Core)
    ↓
Application Layer (Infrastructure)
    ↓
Presentation Layer (API)
    ↑
External Systems (Fast 800 API)
```

### Layer Responsibilities

#### Fast800Helper.Core
- **Entities**: Database models (UserAccount, DailyNutrition, ShoppingListItem, MacroTarget, AuthenticationToken)
- **Models**: DTOs for API responses and Fast 800 API responses
- **No external dependencies**: Only depends on System and Microsoft.EntityFrameworkCore

#### Fast800Helper.Infrastructure
- **DbContext**: Entity Framework Core configuration
- **Repositories**: Data access patterns (if needed)
- **External Services**: Fast 800 API client, Authentication service
- **Dependency Injection**: Service registrations

#### Fast800Helper.API
- **Controllers**: HTTP endpoints
- **Middleware**: Custom middleware for cross-cutting concerns
- **Configuration**: Application startup and setup
- **Static Files**: Frontend files served from wwwroot

### Data Flow

```
Browser Request
    ↓
Vue Router (Frontend)
    ↓
API Client (Axios)
    ↓
ASP.NET Controller
    ↓
Service/DbContext
    ↓
SQLite Database
    ↓
(or Fast 800 API for external calls)
```

### Authentication Flow

```
User Credentials
    ↓
PUT /api/authentication/login
    ↓
Fast800AuthenticationService
    ↓
Fast 800 API
    ↓
AccessToken + RefreshToken
    ↓
Stored in DB & LocalStorage
    ↓
Included in subsequent requests
```

### Data Synchronization Strategy

```
Fast 800 API
    ↓
GET /api/nutrition/sync
    ↓
IFast800ApiService.GetDailyDataRangeAsync()
    ↓
Transform to Entity
    ↓
DbContext.SaveChangesAsync()
    ↓
SQLite Database
```

## Design Patterns Used

### Dependency Injection
Services are registered in Program.cs and injected into controllers and other services.

### Repository Pattern (Implicit)
Entity Framework DbContext acts as the repository.

### Service Pattern
Business logic is encapsulated in service classes:
- `IFast800ApiService`: External API integration
- `IAuthenticationService`: Token management

### DTO Pattern
Data Transfer Objects separate API contracts from domain models:
- `LoginRequest` / `AuthenticationResponse`
- `DailyNutritionSummary`
- `ShoppingListItemDto`

## Database Schema

### Users and Authentication
- **UserAccount**: User profile and credentials
- **AuthenticationToken**: Current tokens with expiry

### Nutrition Tracking
- **DailyNutrition**: Daily macro totals and raw JSON
- **MacroTarget**: Target ranges for specific periods

### Shopping
- **ShoppingListItem**: Grocery items with optional macro estimates

### Relationships
- UserAccount → DailyNutrition (1:Many)
- UserAccount → ShoppingListItem (1:Many)
- UserAccount → MacroTarget (1:Many)
- UserAccount → AuthenticationToken (1:1)

## API Design Principles

### RESTful Conventions
- `GET`: Retrieve data
- `POST`: Create new resource
- `PUT`: Update resource
- `DELETE`: Remove resource
- `PATCH`: Partial update (not implemented)

### Response Format
```json
{
  "data": {},
  "message": "Success",
  "timestamp": "2024-01-01T00:00:00Z"
}
```

### Error Handling
- 400 Bad Request: Invalid input
- 401 Unauthorized: Authentication required
- 404 Not Found: Resource doesn't exist
- 500 Internal Server Error: Server error

## Frontend Architecture

### Component Hierarchy
```
App.vue
├── Router (vue-router)
├── Navigation (Global)
└── <router-view>
    ├── LoginView
    ├── DashboardView
    ├── NutritionView
    ├── ShoppingListView
    └── MacroTargetsView
```

### State Management (Pinia)
```
useAuthStore
├── accessToken
├── refreshToken
├── userId
├── isAuthenticated
└── Actions: login(), logout(), refreshAccessToken()
```

### API Communication
```
Component
    ↓
Pinia Store (if needed)
    ↓
apiClient (Axios + interceptors)
    ↓
SET Authorization header
    ↓
Handle 401 responses (logout)
```

## Security Architecture

### Authentication
1. **Credential Exchange**: Frontend sends credentials to backend
2. **Token Issuance**: Backend receives tokens from Fast 800 API
3. **Token Storage**: Tokens stored in browser localStorage and database
4. **Token Refresh**: Automatic refresh before expiration
5. **Token Revocation**: Logout invalidates tokens

### Authorization
- All protected endpoints require Bearer token
- Tokens validated with external Fast 800 API
- User-specific data filtered by userId parameter

### Data Protection
- HTTPS in production (enforced in Startup)
- Passwords hashed before storage
- PII in logs redacted
- Database accessible only through API

## Performance Considerations

### Database Optimization
- **Indexing**: Email indexed for unique constraint
- **Queries**: Async/await for non-blocking I/O
- **Pagination**: Implement for large result sets (future)

### Frontend Optimization
- **Code Splitting**: Routes lazy-loaded
- **Bundling**: Vite optimizes build output
- **Caching**: HTTP caching headers configured

### API Optimization
- **Compression**: Response compression enabled
- **Pagination**: Implement for large datasets
- **Caching**: Response caching for expensive operations

## Testing Strategy

### Unit Tests
- Service layer: Business logic
- Model validation
- Calculation accuracy

### Integration Tests
- API endpoints
- Database operations
- External API integration

### E2E Tests
- User workflows (login → sync → view → logout)
- Error scenarios

## Monitoring and Logging

### Logs Collected
- Application errors
- External API calls
- Database operations
- User actions (optional)

### Log Levels
- **Debug**: Detailed diagnostics
- **Information**: General application flow
- **Warning**: Recoverable issues
- **Error**: Exceptions
- **Fatal**: Application-stopping errors

### Log Output
- **Console**: Development
- **File**: Production (rolling daily)
- **External**: Consider APM services

## Deployment Considerations

### Environment Configuration
- Separate config for Dev/Staging/Prod
- Environment variables override config files
- No secrets in source code

### Database Migrations
- Automatic migration on startup
- Rollback plan for failed migrations
- Backup before production deployment

### API Versioning
- Consider API versioning for future changes
- Deprecation timeline for old versions
- Backward compatibility where possible

## Scaling Strategy

### Horizontal Scaling
- Stateless API design
- Shared SQLite → Consider SQL Server for production
- Session affinity not required

### Vertical Scaling
- Optimize queries
- Add caching layer (Redis)
- Async/parallelization

### Database Scaling
- Current: SQLite (suitable for single user)
- Future: Migrate to SQL Server/PostgreSQL
- Read replicas when scaling
