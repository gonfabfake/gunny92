@echo off
chcp 65001 >nul
set "MODELO=%USERPROFILE%\Desktop\Kit_LFM3_Windows\modelos\LFM3-1.7B-Q4_K_M.gguf"
if not exist "%MODELO%" (
 echo Modelo nao encontrado em: %MODELO%
 echo Edite este arquivo e ajuste o caminho MODELO para seu arquivo GGUF.
 pause
 exit /b 1
)
where llama-server >nul 2>nul
if errorlevel 1 (
 echo llama-server nao localizado no PATH. Feche e reabra o terminal apos instalar pelo winget.
 pause
 exit /b 1
)
echo Iniciando LFM3 na porta 8080; mantenha esta janela aberta.
llama-server -m "%MODELO%" --host 127.0.0.1 --port 8080 -c 4096 -t 8 -ngl 0
pause
