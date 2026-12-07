# The runtime needs the ASP.NET Core shared framework because ServiceDefaults references it.
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS base
USER $APP_UID
WORKDIR /app

# This stage restores packages and copies the source for the publish stage
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY ["MediaWatchlist.MigrationService/MediaWatchlist.MigrationService.csproj", "MediaWatchlist.MigrationService/"]
COPY ["MediaWatchlist.Data/MediaWatchlist.Data.csproj", "MediaWatchlist.Data/"]
COPY ["MediaWatchlist.ServiceDefaults/MediaWatchlist.ServiceDefaults.csproj", "MediaWatchlist.ServiceDefaults/"]
RUN dotnet restore "./MediaWatchlist.MigrationService/MediaWatchlist.MigrationService.csproj" -r linux-x64 /p:PublishReadyToRun=true
COPY . .
WORKDIR "/src/MediaWatchlist.MigrationService"

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
ARG GIT_COMMIT_SHA
RUN dotnet publish "./MediaWatchlist.MigrationService.csproj" -c $BUILD_CONFIGURATION -o /app/publish -r linux-x64 --no-restore --self-contained false /p:PublishReadyToRun=true /p:UseAppHost=false /p:SourceRevisionId=$GIT_COMMIT_SHA

# Applies pending migrations and exits; run it before deploying a new API version.
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "MediaWatchlist.MigrationService.dll"]
