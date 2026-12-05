# Imagen de la API (.NET 8) — se construye desde la raíz del repositorio
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY GestorReparaciones.sln .
COPY src/GestorReparaciones.Domain/*.csproj src/GestorReparaciones.Domain/
COPY src/GestorReparaciones.Application/*.csproj src/GestorReparaciones.Application/
COPY src/GestorReparaciones.Infrastructure/*.csproj src/GestorReparaciones.Infrastructure/
COPY src/GestorReparaciones.Api/*.csproj src/GestorReparaciones.Api/
RUN dotnet restore src/GestorReparaciones.Api/GestorReparaciones.Api.csproj
COPY src/ src/
RUN dotnet publish src/GestorReparaciones.Api/GestorReparaciones.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "GestorReparaciones.Api.dll"]
