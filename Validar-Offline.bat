@echo off
setlocal
cd /d "%~dp0"
where dotnet >nul 2>&1 || goto erro
if exist .cache-offline rmdir /s /q .cache-offline
set "NUGET_PACKAGES=%CD%\.cache-offline"
dotnet restore Uniaraxa.sln --configfile NuGet.Config --force --no-http-cache -p:NuGetAudit=false || goto erro
dotnet build Uniaraxa.sln --no-restore -p:NuGetAudit=false || goto erro
echo Compilacao offline concluida.
exit /b 0
:erro
echo Falha. Verifique SDK e pasta PacotesNuGet.
exit /b 1
