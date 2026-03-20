# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["PortfolioPulseHub/PortfolioPulseHub.csproj", "PortfolioPulseHub/"]
RUN dotnet restore "PortfolioPulseHub/PortfolioPulseHub.csproj"
COPY . .
WORKDIR "/src/PortfolioPulseHub"
RUN dotnet build "PortfolioPulseHub.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "PortfolioPulseHub.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Final runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
EXPOSE 10000 
# Uses Render's $PORT env var, falls back to 10000 
ENV ASPNETCORE_URLS=http://+:${PORT:-10000}   
ENTRYPOINT ["dotnet", "PortfolioPulseHub.dll"]
