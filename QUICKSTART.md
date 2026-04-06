# Getting Started - Quick Start Guide

This is a comprehensive setup guide to get Fast 800 Helper up and running on your machine.

## Prerequisites

Before starting, ensure you have installed:
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Node.js 18+](https://nodejs.org/)
- [Git](https://git-scm.com/)

## Clone and Setup (5 minutes)

### 1. Clone Repository
```bash
git clone <repository-url>
cd Fast800Helper
```

### 2. Restore .NET Dependencies
```bash
dotnet restore
```

### 3. Setup Frontend
```bash
cd frontend
npm install
cd ..
```

### 4. (Optional) Configure API Endpoint
The default Fast 800 API endpoint is `https://api.fast800.com`. If using a different endpoint, edit `src/Fast800Helper.API/appsettings.json`:
```json
{
  "Fast800Api": {
    "BaseUrl": "https://api.fast800.com"
  }
}
```
**Note:** No API key needed—just your Fast 800 account credentials (email/password).

## Running the Application (2 terminals)

### Terminal 1: Backend API
```bash
cd src/Fast800Helper.API
dotnet run
```
- API available at: `https://localhost:5001` and `http://localhost:5000`
- Swagger UI: `http://localhost:5000/swagger`

### Terminal 2: Frontend Development Server
```bash
cd frontend
npm run dev
```
- Frontend available at: `http://localhost:5173`
- Includes hot module replacement (HMR)

## First Use

1. **Open browser**: http://localhost:5173
2. **Login** with your Fast 800 credentials
3. **Sync data**: Click "Sync Data" on dashboard
4. **Explore**: Navigate to Nutrition, Shopping List, or Macro Targets

## Common Issues

### "Port 5000/5001 already in use"
Change ports in `launchSettings.json`:
```json
"applicationUrl": "https://localhost:5002;http://localhost:5003"
```

### "Cannot connect to Fast 800 API"
- Verify API key in `appsettings.json`
- Check network connectivity
- Review logs in `logs/` directory

### Frontend not loading
- Ensure backend is running on port 5000
- Check browser console (F12) for errors
- Clear browser cache and reload

## Building for Production

### Frontend
```bash
cd frontend
npm run build
```
Output: `src/Fast800Helper.API/wwwroot/`

### Backend
```bash
cd src/Fast800Helper.API
dotnet publish -c Release -o ../../publish
```
Output: `publish/` directory

## Docker (Optional)

Run everything with Docker Compose:
```bash
docker-compose up
```

## Next Steps

1. Read [README.md](../README.md) for complete documentation
2. Review [ARCHITECTURE.md](../ARCHITECTURE.md) for system design
3. Check [BACKEND.md](../BACKEND.md) for backend development
4. Check [FRONTEND.md](../FRONTEND.md) for frontend development

## Getting Help

- Check log files in `logs/` directory for error messages
- Review API response (F12 → Network tab)
- Check console output from backend and frontend servers
- Refer to relevant documentation file

## Next Session

```bash
# From project root
cd src/Fast800Helper.API && dotnet run  # Terminal 1
cd frontend && npm run dev               # Terminal 2
```

Enjoy using Fast 800 Helper! 🚀
