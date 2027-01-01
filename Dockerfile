# Multi-stage build for Vercel Container Runtime.
# Vercel routes traffic to port 80 unless PORT is set in project settings.
# The app binds to 0.0.0.0 on the PORT environment variable.

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Portfolio/Portfolio.csproj Portfolio/
RUN dotnet restore Portfolio/Portfolio.csproj

COPY Portfolio/ Portfolio/
RUN dotnet publish Portfolio/Portfolio.csproj -c Release --no-restore -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled
WORKDIR /app

COPY --from=build /app/publish ./

ENV PORT=80 \
    ASPNETCORE_ENVIRONMENT=Production \
    DOTNET_EnableDiagnostics=0 \
    DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=true

EXPOSE 80
ENTRYPOINT ["dotnet", "Portfolio.dll"]
