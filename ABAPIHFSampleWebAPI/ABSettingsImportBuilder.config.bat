@echo off

set output=SettingsImport.xml
set assembly=ABAPIHFSampleWebAPI.dll
if not exist "%assembly%" set assembly=ABAPIHFSampleWebAPI.exe
set class=AB.APIHFSample.WebAPI.WebApiConfig
set method=GetSettingsSchema
