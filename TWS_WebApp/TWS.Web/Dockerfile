# Stage 1: base runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Stage 2: build environment with .NET SDK and Node for SCSS compilation
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Install Node.js
RUN apt-get update && apt-get install -y curl \
	&& curl -fssL https://deb.nodesource.com/setup_20.x | bash - \
	&& apt-get install -y nodejs \
	&& node -v && npm -v 

# Copy csproj and restore dependencies
COPY ["TWS.Web/TWS.Web.csproj", "TWS.Web/"]
RUN dotnet restore "TWS.Web/TWS.Web.csproj"

# Copy package files for npm install
COPY TWS.Web/package.json TWS.Web/package-lock.json TWS.Web/

# Install npm dependencies
WORKDIR /src/TWS.Web
RUN npm install

# Copy the rest of the application
WORKDIR /src
COPY . .

# Build SCSS to CSS
WORKDIR /src/TWS.Web
RUN npm run build

# Build the rest of the application
RUN dotnet build "TWS.Web.csproj" -c Release -o /app/build

# Stage 3: publish the application
FROM build AS publish
RUN dotnet publish "TWS.Web.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 4: final image with the runtime and published application
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TWS.Web.dll"]