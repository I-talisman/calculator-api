# Етап 1: збірка застосунку в образі з .NET SDK
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /source
COPY global.json ./
COPY src ./src
ARG VERSION=0.0.0
RUN dotnet publish src/Calculator.Api -c Release -o /app -p:Version=$VERSION

# Етап 2: образ для запуску - лише середовище виконання ASP.NET Core
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine
LABEL org.opencontainers.image.source=https://github.com/I-talisman/calculator-api
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "Calculator.Api.dll"]
