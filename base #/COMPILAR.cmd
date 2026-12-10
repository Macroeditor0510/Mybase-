@echo off
setlocal enabledelayedexpansion
cd /d "%~dp0"
title MR - Compilar EXE unico

set "DOTNET=dotnet"
if defined VZX_DOTNET set "DOTNET=%VZX_DOTNET%"
set "PROJ=VZXESP\BASE VZX C#.csproj"
set "OUTDIR=dist"
set "OUT=%OUTDIR%\BASE VZX C#.exe"
set "FEED=https://api.nuget.org/v3/index.json"

echo ============================================
echo   MR - BASE VZX C#   (EXE unico)
echo ============================================
echo.

where %DOTNET% >nul 2>nul
if errorlevel 1 goto noDotnet

%DOTNET% --list-sdks | findstr /b /c:"8." >nul
if errorlevel 1 goto noSdk

if not exist "%PROJ%" goto noProj
if not exist "VZXESP\Native\build.cmd" goto noNative

echo Comprobando fuente NuGet...
%DOTNET% nuget enable source nuget.org >nul 2>nul
%DOTNET% nuget list source | findstr /i "nuget.org" >nul
if errorlevel 1 %DOTNET% nuget add source %FEED% -n nuget.org >nul 2>nul
%DOTNET% nuget list source | findstr /i "nuget.org" >nul
if errorlevel 1 goto noSource

echo Fuente NuGet OK.
echo.

echo Limpiando salida anterior...
if exist "%OUTDIR%" rmdir /s /q "%OUTDIR%"
mkdir "%OUTDIR%" 2>nul

echo Publicando archivo unico autocontenido (puede tardar)...
echo.
%DOTNET% publish "%PROJ%" -c Release -r win-x64 --self-contained true -o "%OUTDIR%" ^
  --source %FEED% ^
  -p:PublishSingleFile=true ^
  -p:IncludeNativeLibrariesForSelfExtract=true ^
  -p:IncludeAllContentForSelfExtract=true ^
  -p:EnableCompressionInSingleFile=true ^
  -p:PublishTrimmed=false ^
  -p:DebugType=None ^
  -p:DebugSymbols=false ^
  -p:SatelliteResourceLanguages=en ^
  -p:PlatformTarget=x64
if errorlevel 1 goto fail
if not exist "%OUT%" goto fail

for %%A in ("%OUT%") do set /a MB=%%~zA/1048576

echo.
echo [OK] EXE unico generado.
echo Archivo: %OUT%   (%MB% MB aprox.)
echo.
echo Ese EXE funciona solo: no requiere .NET ni copiar nada mas.
echo La primera ejecucion extrae el backend nativo y puede tardar unos segundos.
echo.
pause
exit /b 0

:noDotnet
echo [ERROR] No hay dotnet en PATH. Instala el .NET SDK 8 x64.
echo         https://dotnet.microsoft.com/download/dotnet/8.0
pause
exit /b 1

:noSdk
echo [ERROR] dotnet existe pero sin ninguna SDK 8.x. Instala el .NET SDK 8 x64.
echo         https://dotnet.microsoft.com/download/dotnet/8.0
pause
exit /b 1

:noProj
echo [ERROR] No se encontro %PROJ%
pause
exit /b 1

:noNative
echo [ERROR] Falta VZXESP\Native\build.cmd
pause
exit /b 1

:noSource
echo [ERROR] No se pudo registrar la fuente NuGet.
echo         Prueba a mano en una consola:
echo           dotnet nuget list source
echo           dotnet nuget enable source nuget.org
echo           dotnet nuget add source %FEED% -n nuget.org
echo         Y comprueba que hay internet: ping api.nuget.org
pause
exit /b 1

:fail
echo.
echo [ERROR] Fallo la publicacion. Revisa el detalle de arriba.
echo         Si vuelve a salir NU1100, es red o fuente NuGet:
echo           - ping api.nuget.org
echo           - dotnet nuget list source
echo           - busca un NuGet.config con ^<clear/^> en la carpeta o en las superiores
echo         Si sale error de compilacion C++, faltan MSVC Build Tools 2022
echo         con "Desarrollo para el escritorio con C++" y Windows SDK.
echo.
pause
exit /b 1