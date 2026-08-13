# Build: se ejecuta con el "Root Directory" del servicio apuntando a esta carpeta
# (Unidad3-Persistencia-EFCore), así que las rutas son relativas a este proyecto.
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY *.csproj ./
RUN dotnet restore

COPY . .
RUN dotnet publish -c Release -o /app/publish --no-restore

# Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production
# Render inyecta el puerto real en la variable de entorno PORT; 8080 queda como fallback
# para correr el contenedor localmente sin esa variable.
ENTRYPOINT ["sh", "-c", "ASPNETCORE_URLS=http://+:${PORT:-8080} dotnet Unidad3-Persistencia-EFCore.dll"]
