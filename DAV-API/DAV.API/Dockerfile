#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["DAV.API/DAV.API.csproj", "DAV.API/"]
COPY ["DAV.Application/DAV.Application.csproj", "DAV.Application/"]
COPY ["DAV.Domain/DAV.Domain.csproj", "DAV.Domain/"]
COPY ["DAV.Infrastructure/DAV.Infrastructure.csproj", "DAV.Infrastructure/"]
RUN dotnet restore "./DAV.API/DAV.API.csproj"
COPY . .
WORKDIR "/src/DAV.API"
RUN dotnet build "./DAV.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./DAV.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "DAV.API.dll"]