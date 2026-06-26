FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/backend/TapPilot.sln ./src/backend/
COPY src/backend/TapPilot.Contracts/ ./src/backend/TapPilot.Contracts/
COPY src/backend/TapPilot.ServiceDefaults/ ./src/backend/TapPilot.ServiceDefaults/
COPY src/backend/TapPilot.ApplicationService/ ./src/backend/TapPilot.ApplicationService/

RUN dotnet restore src/backend/TapPilot.ApplicationService/TapPilot.ApplicationService.csproj
RUN dotnet publish src/backend/TapPilot.ApplicationService/TapPilot.ApplicationService.csproj \
    -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish .

HEALTHCHECK --interval=30s --timeout=5s --start-period=40s --retries=5 \
    CMD curl -f http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "TapPilot.ApplicationService.dll"]
