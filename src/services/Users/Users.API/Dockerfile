FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY services/Users/Users.API/Users.API.csproj services/Users/Users.API/
COPY services/Users/Users.Application/Users.Application.csproj services/Users/Users.Application/
COPY services/Users/Users.Domain/Users.Domain.csproj services/Users/Users.Domain/
COPY services/Users/Users.Infrastructure/Users.Infrastructure.csproj services/Users/Users.Infrastructure/
COPY shared/Kernel/Kernel.csproj shared/Kernel/
COPY Contracts/Contracts.csproj Contracts/

RUN dotnet restore "services/Users/Users.API/Users.API.csproj"

COPY services/Users/ services/Users/
COPY shared/ shared/
COPY Contracts/ Contracts/

RUN dotnet publish "services/Users/Users.API/Users.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Users.API.dll"]
