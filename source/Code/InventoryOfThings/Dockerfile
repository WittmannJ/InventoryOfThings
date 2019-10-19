FROM mcr.microsoft.com/dotnet/core/sdk:3.0-buster AS build
WORKDIR /app

# copy csproj and restore as distinct layers
COPY *.sln .
COPY InventoryOfThings/*.csproj ./InventoryOfThings/
COPY InventoryOfThings.Shared/*.csproj ./InventoryOfThings.Shared/
COPY InventoryOfThings.Data/*.csproj ./InventoryOfThings.Data/
RUN dotnet restore

COPY . .
WORKDIR /app/InventoryOfThings
RUN dotnet build

FROM build AS publish
WORKDIR /app/InventoryOfThings
RUN dotnet publish -c Release -o out

FROM mcr.microsoft.com/dotnet/core/aspnet:3.0-buster-slim AS runtime
WORKDIR /app
COPY --from=publish /app/InventoryOfThings/out ./
ENTRYPOINT ["dotnet", "InventoryOfThings.dll"]
