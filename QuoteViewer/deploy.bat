@echo off
setlocal
echo ============================================================
echo  QuoteViewer -- Publish / Deploy
echo ============================================================
echo.

cd /d "%~dp0"

set PUBLISH_DIR=%~dp0publish

echo Cleaning previous publish output...
if exist "%PUBLISH_DIR%" rd /s /q "%PUBLISH_DIR%"

echo Publishing...
dotnet publish QuoteViewer\QuoteViewer.csproj ^
    --configuration Release ^
    --runtime win-x64 ^
    --no-self-contained ^
    -p:Platform=x64 ^
    -p:PublishSingleFile=false ^
    --output "%PUBLISH_DIR%"

if %ERRORLEVEL% neq 0 (
    echo.
    echo [ERROR] Publish failed.
    exit /b %ERRORLEVEL%
)

echo.
echo [OK] Publish complete.
echo      Output: %PUBLISH_DIR%\
echo.
echo Next step: compile installer\QuoteViewer.nsi with NSIS
echo            to produce installer\QuoteViewerSetup.exe
endlocal
