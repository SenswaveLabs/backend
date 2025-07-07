FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
COPY . .

WORKDIR /src/Presentation/Senswave.Presentation.Api

RUN dotnet restore "./Senswave.Api.csproj"
RUN dotnet build "./Senswave.Api.csproj" -c $BUILD_CONFIGURATION
RUN dotnet publish "./Senswave.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final

RUN apt-get update && apt-get install -y curl

WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080
EXPOSE 8081

ENTRYPOINT ["dotnet", "Senswave.Api.dll"]