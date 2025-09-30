# Stage 1: Base runtime image
# This is the lightweight ASP.NET Core runtime image that will actually run the application.
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Stage 2: Build environment
# This stage uses the full .NET SDK (compiler) and Node.js for SCSS/JS asset compilation.
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Install Node.js (for front-end asset pipeline, e.g., SCSS compilation).
RUN apt-get update && apt-get install -y curl \
    && curl -fsSL https://deb.nodesource.com/setup_20.x | bash - \
    && apt-get install -y nodejs \
    && node -v && npm -v 

# Copy only the project file first, to optimize build caching.
COPY ["TWS.Web/TWS.Web.csproj", "TWS.Web/"]
RUN dotnet restore "TWS.Web/TWS.Web.csproj"

# Copy package.json and package-lock.json for Node dependencies.
WORKDIR /src/TWS.Web
COPY TWS.Web/package*.json ./

# Install Node dependencies (e.g., Bootstrap, SCSS compiler).
RUN npm install

# Copy the rest of the solution files.
WORKDIR /src
COPY . .

# Build SCSS into CSS using npm scripts.
WORKDIR /src/TWS.Web
RUN npm run build

# Compile the .NET application in Release mode.
RUN dotnet build "TWS.Web.csproj" -c Release -o /app/build

# Stage 3: Publish the application
# Publish trims down and prepares the build for runtime use.
FROM build AS publish
RUN dotnet publish "TWS.Web.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 4: Final runtime image
# This stage copies the published output into the lightweight runtime container.
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TWS.Web.dll"]

# hello