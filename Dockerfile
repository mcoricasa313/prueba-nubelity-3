# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["pruebatecnica.nubelity.csproj", "./"]
RUN dotnet restore "pruebatecnica.nubelity.csproj"

COPY . .
RUN dotnet publish "pruebatecnica.nubelity.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "pruebatecnica.nubelity.dll"]
