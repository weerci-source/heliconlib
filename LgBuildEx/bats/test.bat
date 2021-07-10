@echo off
cls
set "pathMSTest=C:\Program Files (x86)\Microsoft Visual Studio\2019\Enterprise\Common7\IDE\CommonExtensions\Microsoft\TestWindow"
pushd "%pathMSTest%"
vstest.console.exe "C:\temp\LiteGeneLib\LiteGLTests\bin\TRIAL_DEBUG\LiteGLTests.dll" /ResultsDirectory:"c:\log"
pause