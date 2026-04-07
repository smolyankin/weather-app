FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project files
COPY src/WeatherApp.Api/WeatherApp.Api.csproj WeatherApp.Api/
COPY src/WeatherApp.Application/WeatherApp.Application.csproj WeatherApp.Application/
COPY src/WeatherApp.Domain/WeatherApp.Domain.csproj WeatherApp.Domain/
COPY src/WeatherApp.Infrastructure/WeatherApp.Infrastructure.csproj WeatherApp.Infrastructure/

# Restore dependencies
RUN dotnet restore "WeatherApp.Api/WeatherApp.Api.csproj"

# Copy all source files
COPY src/WeatherApp.Api/. WeatherApp.Api/
COPY src/WeatherApp.Application/. WeatherApp.Application/
COPY src/WeatherApp.Domain/. WeatherApp.Domain/
COPY src/WeatherApp.Infrastructure/. WeatherApp.Infrastructure/

# Build and publish
WORKDIR "/src/WeatherApp.Api"
RUN dotnet build "WeatherApp.Api.csproj" -c Release -o /app/build
RUN dotnet publish "WeatherApp.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 5000
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "WeatherApp.Api.dll"]
