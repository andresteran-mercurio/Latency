$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    dotnet run -c Release
}
finally {
    Pop-Location
}
