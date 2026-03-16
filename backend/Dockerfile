# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build

WORKDIR /app

# Copy project files
COPY . .

# Restore and build
RUN dotnet restore
RUN dotnet publish -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine

WORKDIR /app

# Copy from build stage
COPY --from=build /app/publish .

EXPOSE 5000 5001

ENTRYPOINT ["dotnet", "WeatherApi.dll"]
