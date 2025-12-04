# Dockerfile for Task.API (.NET 8)

# Base runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
# Expose HTTP port
EXPOSE 8080
# Bind Kestrel to8080
ENV ASPNETCORE_URLS=http://+:8080

# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy csproj files with correct paths relative to repo root
COPY ["Auth.API/Auth.API/Task.API.csproj", "Auth.API/Auth.API/"]
COPY ["Application/Application.csproj", "Application/"]
COPY ["Infrastructure/Infrastructure.csproj", "Infrastructure/"]
COPY ["Domain/Domain.csproj", "Domain/"]
COPY ["Auth.API/BuildingBlocks/BuildingBlocks/BuildingBlocks.csproj", "Auth.API/BuildingBlocks/BuildingBlocks/"]

# Restore
RUN dotnet restore "Auth.API/Auth.API/Task.API.csproj"

# Copy all source
COPY . .

# Build
WORKDIR "/src/Auth.API/Auth.API"
RUN dotnet build "Task.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Publish
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Task.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Final image
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Task.API.dll"]