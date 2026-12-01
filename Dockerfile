FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY StockFlow.sln ./
COPY StockFlow.Domain/StockFlow.Domain.csproj StockFlow.Domain/
COPY StockFlow.Application/StockFlow.Application.csproj StockFlow.Application/
COPY StockFlow.Infrastructure/StockFlow.Infrastructure.csproj StockFlow.Infrastructure/
COPY StockFlow.Api/StockFlow.Api.csproj StockFlow.Api/

RUN dotnet restore StockFlow.sln

COPY . .
RUN dotnet publish StockFlow.Api/StockFlow.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
ENV TZ=America/Bogota

EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "StockFlow.Api.dll"]
