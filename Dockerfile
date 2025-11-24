# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copy solution file
COPY Fermy-BackEnd.sln ./

# Copy project folder
COPY Fermy-BackEnd/ ./Fermy-BackEnd/

# Restore dependencies
RUN dotnet restore

# Build and publish
RUN dotnet publish Fermy-BackEnd/Fermy-BackEnd.csproj -c Release -o /app/publish

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

# Railway dynamic port
ENV ASPNETCORE_URLS=http://+:${PORT}

COPY --from=build /app/publish .

EXPOSE 80
ENTRYPOINT ["dotnet", "Fermy-BackEnd.dll"]
