@echo off
setlocal
cd /d "%~dp0"
set "NUGET_PACKAGES=%CD%\.cache-offline"
dotnet run --project Uniaraxa.API --no-restore --launch-profile Uniaraxa.API
