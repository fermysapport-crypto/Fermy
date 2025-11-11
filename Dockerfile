# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copy solution and project files
COPY *.sln .
COPY *.csproj ./ 

# Restore packages
RUN dotnet restore

# Copy all project files
COPY . .

# Publish
RUN dotnet publish -c Release -o /app/publish

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

# Bind Kestrel to Railway's dynamic port
ENV ASPNETCORE_URLS=http://+:${PORT}

# Copy published output
COPY --from=build /app/publish .

EXPOSE 80
ENTRYPOINT ["dotnet", "Fermy-BackEnd.dll"]
