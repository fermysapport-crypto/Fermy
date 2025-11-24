# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj
COPY *.csproj ./ 

# Restore
RUN dotnet restore

# Copy the whole project
COPY . .

# Publish
RUN dotnet publish -c Release -o /app/publish

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:${PORT}

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "Fermy-BackEnd.dll"]
