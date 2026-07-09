# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0-preview AS build
WORKDIR /src

# Copy solution and project files for restore
COPY AIJobCopilot.sln .
COPY Directory.Build.props .
COPY src/Domain/AIJobCopilot.Domain.csproj src/Domain/
COPY src/Application/AIJobCopilot.Application.csproj src/Application/
COPY src/Infrastructure/AIJobCopilot.Infrastructure.csproj src/Infrastructure/
COPY src/WebAPI/AIJobCopilot.WebAPI.csproj src/WebAPI/

# Restore dependencies
RUN dotnet restore src/WebAPI/AIJobCopilot.WebAPI.csproj

# Copy all source files and build
COPY . .
RUN dotnet publish src/WebAPI/AIJobCopilot.WebAPI.csproj -c Release -o /app/publish --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0-preview AS runtime
WORKDIR /app

ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:8080

EXPOSE 8080

COPY --from=build /app/publish .

HEALTHCHECK --interval=30s --timeout=10s --start-period=15s --retries=3 \
  CMD curl --fail http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "AIJobCopilot.WebAPI.dll"]
