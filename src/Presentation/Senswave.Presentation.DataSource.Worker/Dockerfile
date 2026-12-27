ARG BUILD_IMAGE_CONFIGURATION=release

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release

COPY . .
WORKDIR /src/Presentation/Senswave.Presentation.DataSource.Worker

RUN dotnet restore "./Senswave.Presentation.DataSource.Worker.csproj"
RUN dotnet build "./Senswave.Presentation.DataSource.Worker.csproj" -c $BUILD_CONFIGURATION
RUN dotnet publish "./Senswave.Presentation.DataSource.Worker.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS build-release
WORKDIR /app
COPY --from=build /app/publish .

RUN apt-get update && apt-get install -y --no-install-recommends curl

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS build-debug
WORKDIR /app
COPY --from=build /app/publish .

RUN apt-get update && apt-get install -y --no-install-recommends curl unzip procps
RUN curl -sSL https://aka.ms/getvsdbgsh | bash /dev/stdin -v latest -l /vsdbg

FROM build-${BUILD_IMAGE_CONFIGURATION} AS final

WORKDIR /app

EXPOSE 5001
EXPOSE 8080

# The app writes its log files here. A new named volume gets this owner too.
RUN mkdir -p logs && chown $APP_UID:$APP_UID logs

USER $APP_UID

ENTRYPOINT ["dotnet", "Senswave.Presentation.DataSource.Worker.dll"]