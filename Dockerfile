# Multi-stage build for .NET API
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy project files
COPY ["src/Fast800Helper.API/Fast800Helper.API.csproj", "src/Fast800Helper.API/"]
COPY ["src/Fast800Helper.Core/Fast800Helper.Core.csproj", "src/Fast800Helper.Core/"]
COPY ["src/Fast800Helper.Infrastructure/Fast800Helper.Infrastructure.csproj", "src/Fast800Helper.Infrastructure/"]

# Restore packages
WORKDIR /src
RUN dotnet restore "src/Fast800Helper.API/Fast800Helper.API.csproj"

# Copy source code
COPY . .

# Build
WORKDIR /src/src/Fast800Helper.API
RUN dotnet build "Fast800Helper.API.csproj" -c Release -o /app/build

# Publish
FROM build AS publish
RUN dotnet publish "Fast800Helper.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .

RUN mkdir -p /app/logs

EXPOSE 5000 5001

ENTRYPOINT ["dotnet", "Fast800Helper.API.dll"]
