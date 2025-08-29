FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 5066

ENV ASPNETCORE_URLS=http://+:5066

USER app
FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG configuration=Release
WORKDIR /src
COPY ["WatchListApp/WatchListApp.csproj", "WatchListApp/"]
RUN dotnet restore "WatchListApp/WatchListApp.csproj"
COPY . .
WORKDIR "/src/WatchListApp"
RUN dotnet build "WatchListApp.csproj" -c $configuration -o /app/build

FROM build AS publish
ARG configuration=Release
RUN dotnet publish "WatchListApp.csproj" -c $configuration -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "WatchListApp.dll"]
