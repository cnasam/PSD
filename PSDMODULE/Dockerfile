#See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80
ENV ASPNETCORE_URLS http://*:80
ENV ASPNETCORE_ENVIRONMENT=Development
EXPOSE 443


FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["PSDMODULE/PSDMODULE.csproj", "PSDMODULE/"]
COPY ["RedisCacheDemo/RedisCacheDemo.csproj", "RedisCacheDemo/"]
COPY ["TokenManager/TokenManager.csproj", "TokenManager/"]
RUN dotnet restore "./PSDMODULE/PSDMODULE.csproj"
COPY . .
WORKDIR "/src/PSDMODULE"
RUN dotnet build "./PSDMODULE.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./PSDMODULE.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "PSDMODULE.dll"]