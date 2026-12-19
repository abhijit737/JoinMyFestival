# Multi-stage Dockerfile for free-tier hosting (Render / Fly.io)
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

COPY CulturalFestivals.slnx ./
COPY src/CulturalFestivals.Domain/CulturalFestivals.Domain.csproj src/CulturalFestivals.Domain/
COPY src/CulturalFestivals.Application/CulturalFestivals.Application.csproj src/CulturalFestivals.Application/
COPY src/CulturalFestivals.Infrastructure/CulturalFestivals.Infrastructure.csproj src/CulturalFestivals.Infrastructure/
COPY src/CulturalFestivals.API/CulturalFestivals.API.csproj src/CulturalFestivals.API/
RUN dotnet restore src/CulturalFestivals.API/CulturalFestivals.API.csproj

COPY src/ src/
RUN dotnet publish src/CulturalFestivals.API/CulturalFestivals.API.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS runtime
WORKDIR /app
RUN useradd -m -u 1001 appuser && chown -R appuser /app
USER appuser

COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "CulturalFestivals.API.dll"]
