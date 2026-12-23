FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY ["src/DailyMesh.KanbanDeck.Api/DailyMesh.KanbanDeck.Api.csproj", "src/DailyMesh.KanbanDeck.Api/"]

RUN dotnet restore "src/DailyMesh.KanbanDeck.Api/DailyMesh.KanbanDeck.Api.csproj"

COPY . .

WORKDIR /src/src/DailyMesh.KanbanDeck.Api

RUN dotnet publish \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

EXPOSE 8080

ENV ASPNETCORE_HTTP_PORTS=8080

COPY --from=build /app/publish .

USER $APP_UID

ENTRYPOINT ["dotnet", "DailyMesh.KanbanDeck.Api.dll"]