FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY services/Books/Books.API/Books.API.csproj services/Books/Books.API/
COPY services/Books/Books.Application/Books.Application.csproj services/Books/Books.Application/
COPY services/Books/Books.Domain/Books.Domain.csproj services/Books/Books.Domain/
COPY services/Books/Books.Infrastructure/Books.Infrastructure.csproj services/Books/Books.Infrastructure/
COPY shared/Kernel/Kernel.csproj shared/Kernel/
COPY Contracts/Contracts.csproj Contracts/

RUN dotnet restore "services/Books/Books.API/Books.API.csproj"

COPY services/Books/ services/Books/
COPY shared/ shared/

RUN dotnet publish "services/Books/Books.API/Books.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Books.API.dll"]
