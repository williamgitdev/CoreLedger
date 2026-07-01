FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["CoreLedger.slnx", "./"]
COPY ["src/CoreLedger.Domain/CoreLedger.Domain.csproj", "src/CoreLedger.Domain/"]
COPY ["src/CoreLedger.Application/CoreLedger.Application.csproj", "src/CoreLedger.Application/"]
COPY ["src/CoreLedger.Infrastructure/CoreLedger.Infrastructure.csproj", "src/CoreLedger.Infrastructure/"]
COPY ["src/CoreLedger.Api/CoreLedger.Api.csproj", "src/CoreLedger.Api/"]
RUN dotnet restore "src/CoreLedger.Api/CoreLedger.Api.csproj"

COPY src/ src/
WORKDIR /src/src/CoreLedger.Api
RUN dotnet publish -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "CoreLedger.Api.dll"]
