@echo off
REM Desregistrar el driver ASCOM. Se autoeleva a Administrador si hace falta.
setlocal

REM --- Autoelevacion: si no somos Admin, relanzar con UAC ---
net session >nul 2>&1
if %errorlevel% neq 0 (
    echo Solicitando privilegios de Administrador...
    powershell -NoProfile -Command "Start-Process -FilePath '%~f0' -Verb RunAs"
    exit /b
)

set REGASM32=%windir%\Microsoft.NET\Framework\v4.0.30319\RegAsm.exe
set REGASM64=%windir%\Microsoft.NET\Framework64\v4.0.30319\RegAsm.exe
set DLL=%~dp0MiFocuserAscom\bin\Debug\ASCOM.MiFocuser.Focuser.dll

if not exist "%DLL%" (
    echo No se encuentra %DLL%
    pause
    exit /b 1
)

echo Desregistrando "%DLL%" en 32 bits...
"%REGASM32%" /unregister "%DLL%"
set ERR32=%errorlevel%
echo   RegAsm 32-bit errorlevel = %ERR32%

echo Desregistrando "%DLL%" en 64 bits...
"%REGASM64%" /unregister "%DLL%"
set ERR64=%errorlevel%
echo   RegAsm 64-bit errorlevel = %ERR64%

echo.
if not "%ERR32%"=="0" (
    echo ERROR: el desregistro 32-bit fallo.
) else if not "%ERR64%"=="0" (
    echo ERROR: el desregistro 64-bit fallo.
) else (
    echo OK: driver desregistrado correctamente en 32 y 64 bits.
)
pause