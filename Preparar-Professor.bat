@echo off
setlocal
cd /d "%~dp0"
where dotnet >nul 2>&1 || goto erro
if not exist PacotesNuGet mkdir PacotesNuGet
if exist .cache-professor rmdir /s /q .cache-professor
dotnet restore Uniaraxa.sln --source https://api.nuget.org/v3/index.json --packages "%CD%\.cache-professor" --force --no-http-cache -p:NuGetAudit=false || goto erro
for /r .cache-professor %%f in (*.nupkg) do copy /y "%%f" "PacotesNuGet\" >nul
call Validar-Offline.bat || goto erro
if exist .cache-professor rmdir /s /q .cache-professor
echo Pronto. Compacte a pasta incluindo PacotesNuGet e excluindo bin, obj e .cache-offline.
exit /b 0
:erro
echo Falha na preparacao. Verifique SDK, internet e mensagens acima.
exit /b 1
