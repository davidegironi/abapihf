@echo off

rem load config
call ABPermissionsImportBuilder.config.bat

rem run backup
..\..\..\ABTools\ABPermissionsImportBuilder\ABPermissionsImportBuilder.exe -o="%output%" -f="%assembly%" -c="%class%" -m="%method%"

exit
