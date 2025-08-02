# Base image with runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080 8081

# Install curl
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

# Build image with SDK
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Set the environment variable for ASP.NET Core environment
ARG ASPNETCORE_ENVIRONMENT
ENV ASPNETCORE_ENVIRONMENT=$ASPNETCORE_ENVIRONMENT

# Determine the build configuration based on the environment
ARG BUILD_CONFIGURATION
ENV BUILD_CONFIGURATION=$BUILD_CONFIGURATION



# Copy solution and shared files for dependency restoration
COPY Cowork.sln ./
COPY Directory.Packages.props ./
COPY Directory.Build.props ./

# Copy individual projects for restore
COPY ["src/Cowork.Framework/Cowork.Framework.csproj", "src/Cowork.Framework/"]
COPY ["src/Cowork.Core.Domain/Cowork.Core.Domain.csproj", "src/Cowork.Core.Domain/"]
COPY ["src/Cowork.Infrastructure.Persistence/Cowork.Infrastructure.Persistence.csproj", "src/Cowork.Infrastructure.Persistence/"]
COPY ["src/Cowork.Core.Application/Cowork.Core.Application.csproj", "src/Cowork.Core.Application/"]
COPY ["src/Cowork.Web.Api/Cowork.Web.Api.csproj", "src/Cowork.Web.Api/"]
COPY ["tests/Cowork.Core.Application.UnitTests/Cowork.Core.Application.Tests.csproj", "tests/Cowork.Core.Application.UnitTests/"]
COPY ["tests/Cowork.Core.Domain.UnitTests/Cowork.Core.Domain.Tests.csproj", "tests/Cowork.Core.Domain.UnitTests/"]
COPY ["tests/Cowork.Framework.UnitTests/Cowork.Framework.Tests.csproj", "tests/Cowork.Framework.UnitTests/"]
COPY ["tests/Cowork.Infrastructure.Tests/Cowork.Infrastructure.Tests.csproj", "tests/Cowork.Infrastructure.Tests/"]

# Restore dependencies
RUN dotnet restore

# Copy remaining files and build
COPY . ./
WORKDIR "/src/src/Cowork.Web.Api"
RUN dotnet build -c $BUILD_CONFIGURATION -o /app/build

# Publish the application
FROM build AS publish
ARG BUILD_CONFIGURATION=$BUILD_CONFIGURATION
RUN dotnet publish -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Final runtime image
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .


HEALTHCHECK --interval=30s --timeout=10s --start-period=5s --retries=3 \
  CMD curl --fail http://localhost:8080/healthz || exit 1

ENTRYPOINT ["dotnet", "Cowork.Web.Api.dll"]
