# Multi-stage Dockerfile for ASP.NET Core MVC EShop application
# Stage 1: Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

# Install Node.js for Tailwind CSS build
RUN curl -fsSL https://deb.nodesource.com/setup_20.x | bash - && apt-get install -y nodejs

WORKDIR /src

# Copy the entire solution
COPY . .

# Restore NuGet packages
RUN dotnet restore "E-Shop/EShop.csproj"

# Install npm dependencies and build Tailwind CSS
WORKDIR /src/E-Shop
RUN npm install
RUN npm run build:tailwind

# Build the application in Release mode
WORKDIR /src
RUN dotnet build "E-Shop/EShop.csproj" -c Release -o /app/build

# Publish the application
RUN dotnet publish "E-Shop/EShop.csproj" -c Release -o /app/publish

# Stage 2: Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0

# Install postgres client tools (for diagnostics)
RUN apt-get update && apt-get install -y postgresql-client && rm -rf /var/lib/apt/lists/*

WORKDIR /app

# Copy published application from build stage
COPY --from=build /app/publish .

# Expose port (Render will override with PORT environment variable)
EXPOSE 5000

# Set environment variables for production
ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://0.0.0.0:5000

# Health check
HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=1 \
	CMD curl -f http://localhost:5000/health || exit 1

# Run the application
ENTRYPOINT ["dotnet", "EShop.dll"]
