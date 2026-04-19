@echo off
chcp 65001 > nul
echo ==========================================
echo   Word Formatter - Build Script
echo ==========================================
echo.

:: التحقق من وجود dotnet
where dotnet >nul 2>nul
if %errorlevel% neq 0 (
    echo [خطأ] .NET SDK غير مثبت. يرجى تثبيته من:
    echo        https://dotnet.microsoft.com/download
    pause
    exit /b 1
)

echo [1/4] استعادة الـ packages...
dotnet restore WordFormatter.sln
if %errorlevel% neq 0 goto :error

echo.
echo [2/4] بناء المشروع...
dotnet build WordFormatter.sln --configuration Release --no-restore
if %errorlevel% neq 0 goto :error

echo.
echo [3/4] إنشاء ملف EXE قابل للتوزيع...
dotnet publish src\WordFormatter.UI\WordFormatter.UI.csproj ^
    --configuration Release ^
    --runtime win-x64 ^
    --self-contained true ^
    -p:PublishSingleFile=true ^
    -p:IncludeNativeLibrariesForSelfExtract=true ^
    --output .\publish ^
    --no-restore
if %errorlevel% neq 0 goto :error

echo.
echo [4/4] إنشاء مجلد Presets...
if not exist ".\publish\Presets" mkdir ".\publish\Presets"

echo.
echo ==========================================
echo   ✅ تم البناء بنجاح!
echo   📁 الملف الناتج: .\publish\WordFormatter.exe
echo ==========================================
echo.
pause
exit /b 0

:error
echo.
echo ==========================================
echo   ❌ فشل البناء! راجع الأخطاء أعلاه.
echo ==========================================
pause
exit /b 1
