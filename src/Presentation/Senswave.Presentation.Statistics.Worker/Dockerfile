ARG BUILD_IMAGE_CONFIGURATION=release

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release

COPY . .
WORKDIR /src/Presentation/Senswave.Presentation.Statistics.Worker

RUN dotnet restore "./Senswave.Presentation.Statistics.Worker.csproj"
RUN dotnet build "./Senswave.Presentation.Statistics.Worker.csproj" -c $BUILD_CONFIGURATION
RUN dotnet publish "./Senswave.Presentation.Statistics.Worker.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS build-release
WORKDIR /app
COPY --from=build /app/publish .

RUN apt-get update && apt-get install -y curl

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS build-debug
WORKDIR /app
COPY --from=build /app/publish .

RUN apt-get update && apt-get install -y curl unzip procps
RUN curl -sSL https://aka.ms/getvsdbgsh | bash /dev/stdin -v latest -l /vsdbg

FROM build-${BUILD_IMAGE_CONFIGURATION} AS final

WORKDIR /app

EXPOSE 5001

ENTRYPOINT ["dotnet", "Senswave.Presentation.Statistics.Worker.dll"]
