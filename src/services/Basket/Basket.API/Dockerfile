FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY services/Basket/Basket.API/Basket.API.csproj services/Basket/Basket.API/
COPY services/Basket/Basket.Application/Basket.Application.csproj services/Basket/Basket.Application/
COPY services/Basket/Basket.Domain/Basket.Domain.csproj services/Basket/Basket.Domain/
COPY services/Basket/Basket.Infrastructure/Basket.Infrastructure.csproj services/Basket/Basket.Infrastructure/
COPY shared/Kernel/Kernel.csproj shared/Kernel/
COPY Contracts/Contracts.csproj Contracts/

RUN dotnet restore "services/Basket/Basket.API/Basket.API.csproj"

COPY services/Basket/ services/Basket/
COPY shared/ shared/
COPY Contracts/ Contracts/

RUN dotnet publish "services/Basket/Basket.API/Basket.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Basket.API.dll"]
