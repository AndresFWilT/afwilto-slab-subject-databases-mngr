FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY afwilto-subject-data-bases-mngr.sln .
COPY src/Domain/Domain.csproj           src/Domain/
COPY src/Application/Application.csproj src/Application/
COPY src/Adapters/Adapters.csproj       src/Adapters/
COPY src/Host/Host.csproj               src/Host/
RUN dotnet restore

COPY . .
RUN dotnet publish src/Host/Host.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "Host.dll"]
