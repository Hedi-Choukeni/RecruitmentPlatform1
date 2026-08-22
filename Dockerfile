# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy csproj and restore dependencies
COPY ["RecruitmentPlatform.csproj", "./"]
RUN dotnet restore "RecruitmentPlatform.csproj"

# Copy all source files and build
COPY . .
RUN dotnet publish "RecruitmentPlatform.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

# Set production environment variables
ENV ASPNETCORE_ENVIRONMENT=Production
ENV DOTNET_RUNNING_IN_CONTAINER=true

# Copy published artifacts
COPY --from=build /app/publish .

# Expose HTTP port (ASP.NET Core default / dynamic port override)
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "RecruitmentPlatform.dll"]
