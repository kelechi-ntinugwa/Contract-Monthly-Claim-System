$ErrorActionPreference = "Stop"

# Add FluentValidation
dotnet add CMCS.Application/CMCS.Application.csproj package FluentValidation
dotnet add CMCS.WebUI/CMCS.WebUI.csproj package FluentValidation.AspNetCore

# Scaffolding Tests project
dotnet new xunit -n CMCS.Tests
dotnet sln CMCS.sln add CMCS.Tests/CMCS.Tests.csproj

# Add references to Tests project
dotnet add CMCS.Tests/CMCS.Tests.csproj reference CMCS.Application/CMCS.Application.csproj
dotnet add CMCS.Tests/CMCS.Tests.csproj reference CMCS.Domain/CMCS.Domain.csproj

# Add Nugets to Tests project
dotnet add CMCS.Tests/CMCS.Tests.csproj package Moq
dotnet add CMCS.Tests/CMCS.Tests.csproj package Microsoft.Extensions.Logging.Abstractions
