FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443
 
RUN --mount=type=secret,id=watchlist-secrets \
    if [ -f /run/secrets/watchlist-secrets ]; then \
        echo "==[ DEBUG ]== Contents of secret file:" && \
        cat /run/secrets/watchlist-secrets; \
    else \
        echo "==[ INFO ]== No secret file found (this is normal for Azure)."; \
    fi

USER app
FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG configuration=Release
WORKDIR /src
COPY ["WatchListApi/WatchListApi.csproj", "WatchListApi/"]
RUN dotnet restore "WatchListApi/WatchListApi.csproj"
COPY . .
WORKDIR "/src/WatchListApi"
RUN dotnet build "WatchListApi.csproj" -c $configuration -o /app/build

FROM build AS publish
ARG configuration=Release
RUN dotnet publish "WatchListApi.csproj" -c $configuration -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "WatchListApi.dll"]
