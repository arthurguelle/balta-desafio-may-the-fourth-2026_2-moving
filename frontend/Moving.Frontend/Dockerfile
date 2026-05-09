# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY frontend/Moving.Frontend/Moving.Frontend.csproj frontend/Moving.Frontend/
RUN dotnet restore frontend/Moving.Frontend/Moving.Frontend.csproj

COPY frontend/ frontend/
RUN dotnet publish frontend/Moving.Frontend/Moving.Frontend.csproj -c Release -o /app/publish

# Runtime stage
FROM nginx:1.27-alpine AS runtime
WORKDIR /usr/share/nginx/html

COPY frontend/Moving.Frontend/nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/publish/wwwroot .

EXPOSE 80
