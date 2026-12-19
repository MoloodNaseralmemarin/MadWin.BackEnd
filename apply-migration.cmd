@echo off
chcp 65001 >nul
set "USERPROFILE=C:\Users\AriaDr"
set "HOMEDRIVE=C:"
set "HOMEPATH=\Users\AriaDr"
set "HOME=C:\Users\AriaDr"
set "APPDATA=C:\Users\AriaDr\AppData\Roaming"
set "LOCALAPPDATA=C:\Users\AriaDr\AppData\Local"
set "ProgramData=C:\ProgramData"
set "NUGET_PACKAGES=C:\Users\AriaDr\.nuget\packages"
set "TEMP=C:\Users\AriaDr\AppData\Local\Temp"
set "TMP=C:\Users\AriaDr\AppData\Local\Temp"
set "DOTNET_CLI_TELEMETRY_OPTOUT=1"
set "ASPNETCORE_ENVIRONMENT=Development"
cd /d F:\16-MadWin\MadWin.BackEnd
call dotnet build MadWin.Api\MadWin.Api.csproj -v q --no-restore
echo BUILD_EXIT=%%ERRORLEVEL%
echo === dotnet ef database update --no-build ===
call dotnet ef database update 20261219104458_AddBrandsColorsProductPrices --project MadWin.Infrastructure --startup-project MadWin.Api --no-build
echo EF_EXIT=%%ERRORLEVEL%
