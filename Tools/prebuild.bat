rem this needs to be run using a start /wait command or else the web service will fail.  
exit 0 
rem
cd
cd %~p0
cd 
Lyt.Translator.Cli.exe AstroPicLanguages.json
cd 
exit 0
