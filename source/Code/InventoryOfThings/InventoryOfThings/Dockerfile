FROM microsoft/dotnet:2.1-sdk AS build
WORKDIR /app

# copy csproj and restore as distinct layers
COPY ../*.sln .
COPY ../InventoryOfThings/*.csproj ./InventoryOfThings/
COPY ../InventoryOfThings.Core/*.csproj ./InventoryOfThings.Core/
COPY ../InventoryOfThings.Data/*.csproj ./InventoryOfThings.Data/
RUN dotnet restore

COPY .. .
WORKDIR /app/InventoryOfThings
RUN dotnet build

FROM build AS publish
WORKDIR /app/InventoryOfThings
RUN dotnet publish -c Release -o out

FROM microsoft/dotnet:2.1-aspnetcore-runtime AS runtime
WORKDIR /app
COPY --from=publish /app/InventoryOfThings/out ./
ENTRYPOINT ["dotnet", "InventoryOfThings.dll"]
