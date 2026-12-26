# Build and restore the API and its project dependencies.
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /source

COPY global.json Directory.Build.props Directory.Packages.props ./
COPY Domain/Domain.csproj Domain/
COPY Persistence/Persistence.csproj Persistence/
COPY Application/Application.csproj Application/
COPY Service/Service.csproj Service/
RUN dotnet restore Service/Service.csproj

COPY . .

# Publish the API.
FROM build AS publish-api
RUN dotnet publish Service/Service.csproj -c Release -o /app --no-restore

# Generate a self-contained EF migration bundle. These values are design-time
# placeholders; the migrations container receives the real values from Compose.
FROM build AS migrations-build
ARG TARGETARCH
ENV TODO_DB_HOST=localhost \
    TODO_DB_PORT=3306 \
    TODO_DB_USER=build-user \
    TODO_DB_PASS=build-password \
    TODO_DB_NAME=build-database \
    DBMAJORVERSION=12 \
    DBMINORVERSION=3 \
    DBBUILDVERSION=3

RUN dotnet tool install --tool-path /tools dotnet-ef --version 11.0.1
RUN case "$TARGETARCH" in \
    amd64) echo linux-x64 ;; \
    arm64) echo linux-arm64 ;; \
    *) echo "Arquitetura não suportada: $TARGETARCH" >&2; exit 1 ;; \
    esac > /tmp/rid
RUN /tools/dotnet-ef migrations bundle \
    --project Persistence/Persistence.csproj \
    --startup-project Persistence/Persistence.csproj \
    --context TodoDbContext \
    --configuration Release \
    --self-contained -r "$(cat /tmp/rid)" \
    --output /bundles/efbundle-todo \
    --force

# Small runtime image for the one-shot migration service.
FROM mcr.microsoft.com/dotnet/runtime-deps:11.0 AS migrations
WORKDIR /app
ENV DOTNET_BUNDLE_EXTRACT_BASE_DIR=/tmp/dotnet-bundle
COPY --from=migrations-build --chmod=0555 /bundles/ ./
COPY --chmod=0555 docker/migrate.sh /usr/local/bin/migrate
USER $APP_UID
ENTRYPOINT ["migrate"]

# API runtime image.
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS api
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
RUN mkdir -p /app/logs /app/internal_logs \
    && chown "$APP_UID" /app/logs /app/internal_logs
COPY --from=publish-api /app ./
COPY --chmod=0555 docker/healthcheck.sh /usr/local/bin/healthcheck
EXPOSE 8080
USER $APP_UID
HEALTHCHECK --interval=10s --timeout=5s --start-period=30s --start-interval=2s --retries=5 \
    CMD ["healthcheck", "8080", "/health/ready"]
ENTRYPOINT ["dotnet", "Service.dll"]

# Frontend served by Nginx, which proxies API requests over the Compose network.
FROM nginx:alpine AS site
COPY Presentation/ /usr/share/nginx/html/
COPY docker/nginx.conf /etc/nginx/conf.d/default.conf
EXPOSE 80
