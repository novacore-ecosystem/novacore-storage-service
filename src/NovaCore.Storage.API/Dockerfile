# Build from the repository root:
#   docker build -f src/NovaCore.Storage.API/Dockerfile --secret id=nuget_token,env=NUGET_TOKEN .
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app

COPY ["Directory.Build.props", "Directory.Packages.props", "global.json", "nuget.config", "./"]
COPY ["src/NovaCore.Storage.API/NovaCore.Storage.API.csproj", "src/NovaCore.Storage.API/"]
COPY ["src/NovaCore.Storage.Application/NovaCore.Storage.Application.csproj", "src/NovaCore.Storage.Application/"]
COPY ["src/NovaCore.Storage.Domain/NovaCore.Storage.Domain.csproj", "src/NovaCore.Storage.Domain/"]
COPY ["src/NovaCore.Storage.Infrastructure/NovaCore.Storage.Infrastructure.csproj", "src/NovaCore.Storage.Infrastructure/"]
COPY ["src/NovaCore.Storage.Persistence/NovaCore.Storage.Persistence.csproj", "src/NovaCore.Storage.Persistence/"]

# The feed credential only exists during this step and is never stored in a layer
RUN --mount=type=secret,id=nuget_token \
    env "NuGetPackageSourceCredentials_github-nova=Username=docker;Password=$(cat /run/secrets/nuget_token)" \
    dotnet restore "src/NovaCore.Storage.API/NovaCore.Storage.API.csproj"

COPY src/ src/

RUN dotnet publish "src/NovaCore.Storage.API/NovaCore.Storage.API.csproj" -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

USER $APP_UID

EXPOSE 8080

ENTRYPOINT ["dotnet", "NovaCore.Storage.API.dll"]

