@echo off

set /p name=Enter the name of the service to create:

echo Creating service %name%...

cd src/services
mkdir %name%
cd %name%

@echo creating projects...
dotnet new webapi -n %name%.API
dotnet new classlib -n %name%.Application
dotnet new classlib -n %name%.Domain
dotnet new classlib -n %name%.Infrastructure

cd ../../..

@echo adding projects to solution 
dotnet sln add src/services/%name%/%name%.API/%name%.API.csproj
dotnet sln add src/services/%name%/%name%.Application/%name%.Application.csproj
dotnet sln add src/services/%name%/%name%.Domain/%name%.Domain.csproj
dotnet sln add src/services/%name%/%name%.Infrastructure/%name%.Infrastructure.csproj

@echo adding relevant project references and packages...

cd src/services/%name%/

@echo API
dotnet add %name%.API/%name%.API.csproj reference %name%.Application/%name%.Application.csproj
dotnet add %name%.API/%name%.API.csproj reference %name%.Infrastructure/%name%.Infrastructure.csproj

dotnet add %name%.API/%name%.API.csproj package Microsoft.EntityFrameworkCore.Design

@echo Application
dotnet add %name%.Application/%name%.Application.csproj reference %name%.Domain/%name%.Domain.csproj

dotnet add %name%.Application/%name%.Application.csproj package FluentValidation.DependencyInjectionExtensions
dotnet add %name%.Application/%name%.Application.csproj package MassTransit
dotnet add %name%.Application/%name%.Application.csproj package MediatR


@echo Domain
dotnet add %name%.Domain/%name%.Domain.csproj reference ../../shared/Kernel/Kernel.csproj

@echo Infrastructure
dotnet add %name%.Infrastructure/%name%.Infrastructure.csproj reference %name%.Application/%name%.Application.csproj
dotnet add %name%.Infrastructure/%name%.Infrastructure.csproj reference %name%.Domain/%name%.Domain.csproj

dotnet add %name%.Infrastructure/%name%.Infrastructure.csproj package  MassTransit.RabbitMQ
dotnet add %name%.Infrastructure/%name%.Infrastructure.csproj package  Microsoft.EntityFrameworkCore
dotnet add %name%.Infrastructure/%name%.Infrastructure.csproj package Microsoft.EntityFrameworkCore.Design

dotnet add %name%.Infrastructure/%name%.Infrastructure.csproj package Microsoft.EntityFrameworkCore.Relational
dotnet add %name%.Infrastructure/%name%.Infrastructure.csproj package Npgsql.EntityFrameworkCore.PostgreSQL



echo Service Created! =]