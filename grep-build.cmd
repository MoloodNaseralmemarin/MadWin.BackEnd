@echo off
chcp 65001 >nul
findstr /C:"Build succeeded" /C:"error" /C:"BUILD_EXIT" /C:"Error" "F:\16-MadWin\MadWin.BackEnd\build-api.log" | findstr /V "warning CS"
echo EXIT=0
