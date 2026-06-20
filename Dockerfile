FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY LogiTrack.Core/LogiTrack.Core.csproj                         LogiTrack.Core/
COPY LogiTrack.Infrastructure/LogiTrack.Infrastructure.csproj     LogiTrack.Infrastructure/
COPY LogiTrack/LogiTrack.csproj                                    LogiTrack/

RUN dotnet restore LogiTrack/LogiTrack.csproj

COPY LogiTrack.Core/          LogiTrack.Core/
COPY LogiTrack.Infrastructure/ LogiTrack.Infrastructure/
COPY LogiTrack/               LogiTrack/

RUN dotnet publish LogiTrack/LogiTrack.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "LogiTrack.dll"]
