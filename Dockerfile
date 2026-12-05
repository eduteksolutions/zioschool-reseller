
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ZioReseller/ZioReseller.csproj ZioReseller/
RUN dotnet restore ZioReseller/ZioReseller.csproj

COPY . .
RUN dotnet publish ZioReseller/ZioReseller.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "ZioReseller.dll"]
