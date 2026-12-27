# 1. aşama: derle
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY BugTracker.Api.csproj .
RUN dotnet restore
COPY . .
RUN dotnet publish -c Release -o /app

# 2. aşama: yalnızca çalışma zamanı
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
RUN mkdir Logs && chown $APP_UID Logs
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "BugTracker.Api.dll"]
