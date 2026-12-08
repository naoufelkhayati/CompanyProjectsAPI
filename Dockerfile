# -----------------------------------------------------------
# Étape 1 : Phase de compilation (SDK complet .NET 10)
# -----------------------------------------------------------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copie isolée du fichier .csproj pour mettre en cache la restauration des paquets
COPY src/CompanyProjectsApi/CompanyProjectsApi.csproj src/CompanyProjectsApi/

# Restauration des dépendances NuGet
RUN dotnet restore src/CompanyProjectsApi/CompanyProjectsApi.csproj

# Copie de l'intégralité du code source
COPY . .

# Compilation et publication des artefacts binaires en mode Release
RUN dotnet publish src/CompanyProjectsApi/CompanyProjectsApi.csproj -c Release -o /app/publish

# -----------------------------------------------------------
# Étape 2 : Phase d'exécution (Runtime léger ASP.NET 10)
# -----------------------------------------------------------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# Déclaration du port d'écoute interne par défaut d'ASP.NET Core (8080)
EXPOSE 8080

# Copie des binaires compilés depuis l'étape précédente
COPY --from=build /app/publish .

# Définition du point d'entrée pour lancer l'API
ENTRYPOINT ["dotnet", "CompanyProjectsApi.dll"]