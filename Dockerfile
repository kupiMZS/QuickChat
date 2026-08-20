# ============================================================
# BUILD STAGE
# ============================================================
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy csproj files and restore dependencies
COPY ["QuickChat.Api/QuickChat.Api.csproj", "QuickChat.Api/"]
COPY ["QuickChat.Core/QuickChat.Core.csproj", "QuickChat.Core/"]
COPY ["QuickChat.Infrastructure/QuickChat.Infrastructure.csproj", "QuickChat.Infrastructure/"]
RUN dotnet restore "QuickChat.Api/QuickChat.Api.csproj"

# Copy everything else and build
COPY . .
WORKDIR "/src/QuickChat.Api"
RUN dotnet build "QuickChat.Api.csproj" -c Release -o /app/build

# ============================================================
# PUBLISH STAGE
# ============================================================
FROM build AS publish
RUN dotnet publish "QuickChat.Api.csproj" -c Release -o /app/publish

# ============================================================
# RUNTIME STAGE
# ============================================================
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
EXPOSE 8080

# Create non-root user (check if exists first, use different UID)
RUN if ! id -u appuser >/dev/null 2>&1; then \
        useradd -m -u 1001 appuser; \
    else \
        echo "User appuser already exists"; \
    fi
USER appuser

COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "QuickChat.Api.dll"]
