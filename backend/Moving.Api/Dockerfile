# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY backend/Moving.slnx backend/Moving.slnx
COPY backend/Moving.Api/Moving.Api.csproj backend/Moving.Api/
COPY backend/Moving.Application/Moving.Application.csproj backend/Moving.Application/
COPY backend/Moving.Core/Moving.Core.csproj backend/Moving.Core/
COPY backend/Moving.Infra/Moving.Infra.csproj backend/Moving.Infra/
COPY backend/Moving.Ai/Moving.Ai.csproj backend/Moving.Ai/

RUN dotnet restore backend/Moving.Api/Moving.Api.csproj

COPY backend/ backend/
RUN dotnet publish backend/Moving.Api/Moving.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Moving.Api.dll"]
