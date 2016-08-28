@echo off

rem load config
call ABSettingsImportBuilder.config.bat

rem run backup
..\..\..\ABTools\ABSettingsImportBuilder\ABSettingsImportBuilder.exe -o="%output%" -f="%assembly%" -c="%class%" -m="%method%" -o="%output%" -f="%assembly%" -c="%class%" -m="%method%"

exit
