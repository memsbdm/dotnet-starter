FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

ARG BUILD_CONFIGURATION=Release

WORKDIR /source

COPY Starter.Api/Starter.Api.csproj Starter.Api/
COPY Starter.Application/Starter.Application.csproj Starter.Application/
COPY Starter.Domain/Starter.Domain.csproj Starter.Domain/
COPY Starter.Infrastructure/Starter.Infrastructure.csproj Starter.Infrastructure/

RUN dotnet restore Starter.Api/Starter.Api.csproj

COPY Starter.Api/ Starter.Api/
COPY Starter.Application/ Starter.Application/
COPY Starter.Domain/ Starter.Domain/
COPY Starter.Infrastructure/ Starter.Infrastructure/
COPY .editorconfig ./

RUN dotnet publish Starter.Api/Starter.Api.csproj \
    --configuration $BUILD_CONFIGURATION \
    --output /app/publish \
    --no-restore \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

ENV ASPNETCORE_HTTP_PORTS=8080

EXPOSE 8080

COPY --from=build --chown=$APP_UID:$APP_UID /app/publish ./

USER $APP_UID

ENTRYPOINT ["dotnet", "Starter.Api.dll"]
