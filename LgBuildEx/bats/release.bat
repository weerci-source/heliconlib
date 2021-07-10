@echo off
cls
set "pathMSBuild="C:\Program Files (x86)\Microsoft Visual Studio\2019\Enterprise\MSBuild\Current\Bin"
pushd "%pathMSBuild%"
msbuild.exe "C:\temp\LiteGeneLib\LiteGL\LiteGL.csproj" /p:configuration=release 
