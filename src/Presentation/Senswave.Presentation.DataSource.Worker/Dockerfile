
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release

COPY . .

WORKDIR /src/Presentation/Senswave.Presentation.DataSource.Worker

RUN dotnet restore "./Senswave.Presentation.DataSource.Worker.csproj"
RUN dotnet build "./Senswave.Presentation.DataSource.Worker.csproj" -c $BUILD_CONFIGURATION
RUN dotnet publish "./Senswave.Presentation.DataSource.Worker.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final

RUN apt-get update && apt-get install -y curl

WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 5001
EXPOSE 8080

ENTRYPOINT ["dotnet", "Senswave.Presentation.DataSource.Worker.dll"]