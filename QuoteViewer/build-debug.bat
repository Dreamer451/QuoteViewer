@echo off
setlocal
echo ============================================================
echo  QuoteViewer -- Debug Build
echo ============================================================
echo.

cd /d "%~dp0"

dotnet build QuoteViewer\QuoteViewer.csproj ^
    --configuration Debug ^
    -p:Platform=x64

if %ERRORLEVEL% neq 0 (
    echo.
    echo [ERROR] Build failed.
    exit /b %ERRORLEVEL%
)

echo.
echo [OK] Debug build complete.
echo      Output: QuoteViewer\bin\x64\Debug\net9.0-windows\
endlocal
