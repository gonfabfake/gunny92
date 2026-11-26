@echo off
setlocal
set "PLAYER=D:\DDTANK ARQUIVOS\quests1\tool\flashplayer_11_sa_debug_32bit.exe"

if "%~1"=="" (
  echo Uso: AbrirSWF.cmd "caminho\arquivo.swf"
  echo.
  echo Abre o SWF no Flash Player Standalone Debug.
  exit /b 1
)

if not exist "%PLAYER%" (
  echo Erro: Flash Player nao encontrado em "%PLAYER%"
  exit /b 1
)

if not exist "%~1" (
  echo Aviso: arquivo SWF nao encontrado: "%~1"
)

start "" "%PLAYER%" "%~1"
exit /b %ERRORLEVEL%
