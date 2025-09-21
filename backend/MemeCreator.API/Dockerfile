FROM mcr.microsoft.com/dotnet/aspnet:8.0-jammy AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0-jammy AS build
WORKDIR /src
COPY ["MemeCreator.API.csproj", "."]
RUN dotnet restore "MemeCreator.API.csproj"
COPY . .
RUN dotnet build "MemeCreator.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "MemeCreator.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app

# Install fonts
RUN apt-get update && apt-get install -y \
    fonts-liberation \
    fonts-dejavu-core \
    fonts-freefont-ttf \
    && rm -rf /var/lib/apt/lists/*

COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "MemeCreator.API.dll"]
