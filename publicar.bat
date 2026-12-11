@echo off
setlocal
cd /d "%~dp0"
echo A publicar o LerCC...
if exist "publicar" rmdir /s /q "publicar"

set "PROJ=src\LerCC\LerCC.csproj"
set "PROPS=/p:Configuration=Release /p:RuntimeIdentifier=win-x64 /p:SelfContained=true /p:PublishSingleFile=true /p:PublishDir=%~dp0publicar\LerCC\"

set "DOTNET="
where dotnet >nul 2>nul && set "DOTNET=dotnet"
if not defined DOTNET if exist "%ProgramFiles%\dotnet\dotnet.exe" set "DOTNET=%ProgramFiles%\dotnet\dotnet.exe"

if defined DOTNET (
  "%DOTNET%" msbuild "%PROJ%" /restore /t:Publish %PROPS%
  goto verificar
)

set "MSBUILD="
set "VSWHERE=%ProgramFiles(x86)%\Microsoft Visual Studio\Installer\vswhere.exe"
if exist "%VSWHERE%" (
  for /f "usebackq delims=" %%i in (`"%VSWHERE%" -latest -prerelease -products * -requires Microsoft.Component.MSBuild -find MSBuild\**\Bin\MSBuild.exe`) do set "MSBUILD=%%i"
)
if not defined MSBUILD (
  echo Nao encontrei o .NET SDK nem o Visual Studio.
  echo Instale o .NET 8 SDK: https://dotnet.microsoft.com/download/dotnet/8.0
  pause
  exit /b 1
)
"%MSBUILD%" "%PROJ%" /restore /t:Publish %PROPS%

:verificar
if not exist "publicar\LerCC\LerCC.exe" (
  echo.
  echo ERRO na publicacao.
  pause
  exit /b 1
)
del /q "publicar\LerCC\*.pdb" 2>nul
copy /y "docs\LEIA-ME.txt" "publicar\LerCC\" >nul
powershell -NoProfile -Command "Compress-Archive -Path 'publicar\LerCC\*' -DestinationPath 'publicar\LerCC-win-x64.zip' -Force"
echo.
echo Feito: publicar\LerCC-win-x64.zip
pause
