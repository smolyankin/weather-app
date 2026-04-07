# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy project files
COPY src/WeatherApp.Presentation/WeatherApp.Presentation.csproj WeatherApp.Presentation/
COPY src/WeatherApp.Application/WeatherApp.Application.csproj WeatherApp.Application/
COPY src/WeatherApp.Domain/WeatherApp.Domain.csproj WeatherApp.Domain/
COPY src/WeatherApp.Infrastructure/WeatherApp.Infrastructure.csproj WeatherApp.Infrastructure/

# Restore dependencies
RUN dotnet restore "WeatherApp.Presentation/WeatherApp.Presentation.csproj"

# Copy all source files
COPY src/WeatherApp.Presentation/. WeatherApp.Presentation/
COPY src/WeatherApp.Application/. WeatherApp.Application/
COPY src/WeatherApp.Domain/. WeatherApp.Domain/
COPY src/WeatherApp.Infrastructure/. WeatherApp.Infrastructure/

# Build and publish
WORKDIR "/src/WeatherApp.Presentation"
RUN dotnet build "WeatherApp.Presentation.csproj" -c Release -o /app/build
RUN dotnet publish "WeatherApp.Presentation.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "WeatherApp.Presentation.dll"]
