$ErrorActionPreference = "Stop"
dotnet add CMCS.Infrastructure/CMCS.Infrastructure.csproj package Microsoft.AspNetCore.Identity.EntityFrameworkCore | Out-File packages.log -Append
dotnet add CMCS.Infrastructure/CMCS.Infrastructure.csproj package Microsoft.EntityFrameworkCore.SqlServer | Out-File packages.log -Append
dotnet add CMCS.WebUI/CMCS.WebUI.csproj package Microsoft.EntityFrameworkCore.Design | Out-File packages.log -Append
dotnet add CMCS.WebUI/CMCS.WebUI.csproj package Microsoft.EntityFrameworkCore.SqlServer | Out-File packages.log -Append
dotnet build -clp:ErrorsOnly | Out-File build.log -Append
