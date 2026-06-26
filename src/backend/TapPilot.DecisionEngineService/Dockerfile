FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/backend/TapPilot.sln ./src/backend/
COPY src/backend/TapPilot.Contracts/ ./src/backend/TapPilot.Contracts/
COPY src/backend/TapPilot.ServiceDefaults/ ./src/backend/TapPilot.ServiceDefaults/
COPY src/backend/TapPilot.DecisionEngineService/ ./src/backend/TapPilot.DecisionEngineService/

RUN dotnet restore src/backend/TapPilot.DecisionEngineService/TapPilot.DecisionEngineService.csproj
RUN dotnet publish src/backend/TapPilot.DecisionEngineService/TapPilot.DecisionEngineService.csproj \
    -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "TapPilot.DecisionEngineService.dll"]
