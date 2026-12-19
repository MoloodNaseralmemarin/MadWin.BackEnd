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
cd /d F:\16-MadWin\MadWin.BackEnd\MadWin.Api
dotnet build --no-restore -nologo -clp:NoSummary
echo BUILD_EXIT=%%ERRORLEVEL%%
