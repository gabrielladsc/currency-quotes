# syntax=docker/dockerfile:1
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source

# Project files are copied first so that restored packages stay cached while only code changes.
COPY nuget.config Directory.Build.props Directory.Packages.props ./
COPY src/CurrencyQuotes.Domain/*.csproj src/CurrencyQuotes.Domain/
COPY src/CurrencyQuotes.Application/*.csproj src/CurrencyQuotes.Application/
COPY src/CurrencyQuotes.Infrastructure/*.csproj src/CurrencyQuotes.Infrastructure/
COPY src/CurrencyQuotes.Api/*.csproj src/CurrencyQuotes.Api/
COPY src/CurrencyQuotes.Worker/*.csproj src/CurrencyQuotes.Worker/
RUN dotnet restore src/CurrencyQuotes.Api && dotnet restore src/CurrencyQuotes.Worker

COPY src/ src/
RUN dotnet publish src/CurrencyQuotes.Api --no-restore --configuration Release --output /published/api
RUN dotnet publish src/CurrencyQuotes.Worker --no-restore --configuration Release --output /published/worker

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS api
# curl is only needed by the container healthcheck.
RUN apt-get update && apt-get install --yes --no-install-recommends curl
WORKDIR /app
COPY --from=build /published/api ./
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "CurrencyQuotes.Api.dll"]

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS worker
WORKDIR /app
COPY --from=build /published/worker ./
USER $APP_UID
ENTRYPOINT ["dotnet", "CurrencyQuotes.Worker.dll"]
