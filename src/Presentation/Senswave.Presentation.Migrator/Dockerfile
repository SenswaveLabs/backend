FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release

COPY . .
WORKDIR /src/Presentation/Senswave.Presentation.Migrator

RUN dotnet publish "./Senswave.Presentation.Migrator.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
# Npgsql looks for this library and prints an error to the log without it.
RUN apt-get update && apt-get install -y --no-install-recommends libgssapi-krb5-2
COPY --from=build /app/publish .

USER $APP_UID

ENTRYPOINT ["dotnet", "Senswave.Presentation.Migrator.dll"]
