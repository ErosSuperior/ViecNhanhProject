# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj files and restore dependencies
COPY ["ViecNhanh/ViecNhanh.API/ViecNhanh.API.csproj", "ViecNhanh.API/"]
COPY ["ViecNhanh/ViecNhanh.Application/ViecNhanh.Application.csproj", "ViecNhanh.Application/"]
COPY ["ViecNhanh/ViecNhanh.Domain/ViecNhanh.Domain.csproj", "ViecNhanh.Domain/"]
COPY ["ViecNhanh/ViecNhanh.Infrastructure/ViecNhanh.Infrastructure.csproj", "ViecNhanh.Infrastructure/"]

RUN dotnet restore "ViecNhanh.API/ViecNhanh.API.csproj"

# Copy everything else and build
COPY ViecNhanh/. .
WORKDIR "/src/ViecNhanh.API"
RUN dotnet build "ViecNhanh.API.csproj" -c Release -o /app/build

# Stage 2: Publish
FROM build AS publish
RUN dotnet publish "ViecNhanh.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 3: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 80
EXPOSE 443

COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ViecNhanh.API.dll"]

