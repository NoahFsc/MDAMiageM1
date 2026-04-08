# Stage 1: Base runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080

# Stage 2: Build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copie de la solution et des fichiers de projets
COPY MDABackend.sln ./
COPY MDADomain/MDADomain.csproj ./MDADomain/
COPY MDADataProvider/MDADataProvider.csproj ./MDADataProvider/
COPY MDARestAPI/MDARestAPI.csproj ./MDARestAPI/
COPY MDAUnitTest/MDAUnitTest.csproj ./MDAUnitTest/

# Build du projet
RUN dotnet restore MDABackend.sln
COPY . .
WORKDIR /src/MDARestAPI
RUN dotnet build MDARestAPI.csproj -c Release -o /app/build

# Stage 3: Publish
FROM build AS publish
WORKDIR /src/MDARestAPI
RUN dotnet publish MDARestAPI.csproj -c Release -o /app/publish /p:UseAppHost=false

# Stage 4: Final
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Créer les dossiers uploads
RUN mkdir -p /app/wwwroot/uploads/images
RUN mkdir -p /app/uploads/documents
COPY --from=build /src/MDARestAPI/uploads/documents/ /app/uploads/documents/

# Création d'un utilisateur non-root pour exécuter l'application
RUN addgroup --system --gid 1001 dotnet && \
    adduser --system --uid 1001 --ingroup dotnet dotnet && \
    chown -R dotnet:dotnet /app

USER dotnet

ENTRYPOINT ["dotnet", "MDARestAPI.dll"]
