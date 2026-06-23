FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/LogiTrack.Domain/LogiTrack.Domain.csproj src/LogiTrack.Domain/
COPY src/LogiTrack.Application/LogiTrack.Application.csproj src/LogiTrack.Application/
COPY src/LogiTrack.Infrastructure/LogiTrack.Infrastructure.csproj src/LogiTrack.Infrastructure/
COPY src/LogiTrack.API/LogiTrack.API.csproj src/LogiTrack.API/

RUN dotnet restore src/LogiTrack.API/LogiTrack.API.csproj

COPY src/ src/

RUN dotnet build src/LogiTrack.API/LogiTrack.API.csproj -c Release -o /app/build

FROM build AS publish
RUN dotnet publish src/LogiTrack.API/LogiTrack.API.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

ENTRYPOINT ["dotnet", "LogiTrack.API.dll"]