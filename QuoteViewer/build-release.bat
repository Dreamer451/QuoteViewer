@echo off
setlocal
echo ============================================================
echo  QuoteViewer -- Release Build
echo ============================================================
echo.

cd /d "%~dp0"

dotnet build QuoteViewer\QuoteViewer.csproj ^
    --configuration Release ^
    --runtime win-x64 ^
    --no-self-contained ^
    -p:Platform=x64

if %ERRORLEVEL% neq 0 (
    echo.
    echo [ERROR] Build failed.
    exit /b %ERRORLEVEL%
)

echo.
echo [OK] Release build complete.
echo      Output: QuoteViewer\bin\Release\net9.0-windows\win-x64\
endlocal
