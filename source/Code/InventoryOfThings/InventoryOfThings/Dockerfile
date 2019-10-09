FROM mcr.microsoft.com/dotnet/core/aspnet:2.1-stretch-slim AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/core/sdk:2.1-stretch AS build
WORKDIR /src
COPY ["InventoryOfThings/InventoryOfThings.csproj", "InventoryOfThings/"]
COPY ["InventoryOfThings.Data/InventoryOfThings.Data.csproj", "InventoryOfThings.Data/"]
COPY ["InventoryOfThings.Core/InventoryOfThings.Core.csproj", "InventoryOfThings.Core/"]
RUN dotnet restore "InventoryOfThings/InventoryOfThings.csproj"
COPY . .
WORKDIR "/src/InventoryOfThings"
RUN dotnet build "InventoryOfThings.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "InventoryOfThings.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "InventoryOfThings.dll"]