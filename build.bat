@echo off
:: Copyright (c) 2026 LanDen Labs - Dennis Lang
setlocal

:: Usage: build.bat [destination-bin-dir]
::   Destination defaults to the BINDIR environment variable.
::   Builds WebCleaner as a single-file exe and installs it as <dest>\WebCleaner.exe
::   Requires the .NET 11 SDK (dotnet) on PATH. The .NET 11 Desktop Runtime must be
::   installed on the target machine (framework-dependent publish).

set "PROG=WebCleaner"
set "CONFIG=Release"
set "RID=win-x64"
set "PROJ=WebCleaner\WebCleaner.csproj"
set "PUBDIR=%~dp0%PROG%\bin\publish"

set "DEST=%~1"
if "%DEST%"=="" set "DEST=%BINDIR%"

if "%DEST%"=="" (
    echo ERROR: No destination given and BINDIR environment variable is not set.
    goto :usage
)
:: Strip quotes and trailing backslash
set "DEST=%DEST:"=%"
if "%DEST:~-1%"=="\" set "DEST=%DEST:~0,-1%"
if not exist "%DEST%\" (
    echo ERROR: Destination "%DEST%" is not a valid directory.
    goto :usage
)

where dotnet >nul 2>nul
if errorlevel 1 (
    echo ERROR: dotnet not found on PATH. Install the .NET SDK.
    exit /b 1
)

echo Build %CONFIG% %PROG% and install to "%DEST%"

:: Kill app if running, so the exe can be replaced
taskkill /IM %PROG%.exe /F 2>nul

pushd "%~dp0"

echo ---- Clean %PROG%
if exist "%PUBDIR%" rmdir /s /q "%PUBDIR%"
for %%d in (obj bin) do (
    if exist "%PROG%\%%d" rmdir /s /q "%PROG%\%%d"
)

echo ---- Publish %CONFIG% %PROG%
dotnet publish "%PROJ%" -c %CONFIG% -r %RID% --self-contained false -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=none -o "%PUBDIR%" -v:minimal -nologo
if errorlevel 1 (
    echo ERROR: dotnet publish failed.
    popd
    exit /b 1
)
if not exist "%PUBDIR%\%PROG%.exe" (
    echo ERROR: Failed to build "%PUBDIR%\%PROG%.exe"
    popd
    exit /b 1
)

echo ---- Copy to "%DEST%"
copy /Y "%PUBDIR%\%PROG%.exe" "%DEST%\%PROG%.exe"
if errorlevel 1 (
    echo ERROR: Copy failed.
    popd
    exit /b 1
)

popd

:: Play happy tone
rundll32 user32.dll,MessageBeep
exit /b 0

:usage
echo.
echo Usage: build.bat ^<destination-bin-dir^>
echo    or set BINDIR to an existing directory and run build.bat with no arguments.
exit /b 1
