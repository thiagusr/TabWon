@echo off
chcp 65001 >nul
setlocal
for %%I in ("%~dp0.") do set "AQUI=%%~fI"
cd /d "%AQUI%"
set "COMPILADO=%AQUI%\Compilado"
set "SAIDA=%AQUI%\Compilado\dist\TabWon"
for %%I in ("%AQUI%\..") do set "DESTINO=%%~fI\TabWon_compilado"
echo ============================================
echo  TabWon - gerar o executável
echo ============================================
if not exist "TabWon.py" ( echo Falta o TabWon.py nesta pasta. & call :pausar & exit /b 1 )
if not exist "TabWon_configs\TabWon_icos.ico" ( echo Falta TabWon_configs\TabWon_icos.ico & call :pausar & exit /b 1 )
if not exist "loader\compilar_loader.bat" ( echo Falta a pasta loader com o compilar_loader.bat & call :pausar & exit /b 1 )
for %%A in (AVISO.md README.md TabWon_LEIA-ME.txt) do if not exist "%%A" ( echo Falta o %%A nesta pasta. & call :pausar & exit /b 1 )
if not exist "requisitos_compilacao.txt" ( echo Falta o requisitos_compilacao.txt nesta pasta. & call :pausar & exit /b 1 )
if not exist "TabWonDBC\TabWonDBC.csproj" if not exist "TabWon_configs\TabWonDBC.exe" echo Atenção: não há a pasta TabWonDBC nem o TabWon_configs\TabWonDBC.exe ^(veja a seção 9 do README^).
if not exist "%COMPILADO%" mkdir "%COMPILADO%"

set "VENV=%COMPILADO%\venv"
set "PY=%COMPILADO%\venv\Scripts\python.exe"
call :preparar_venv
if errorlevel 1 ( call :pausar & exit /b 1 )
"%PY%" -m pip install --upgrade pip
"%PY%" -m pip install -r requisitos_compilacao.txt
if errorlevel 1 ( echo Falha ao instalar os pacotes. Confira a conexão com a internet e rode de novo. & call :pausar & exit /b 1 )

if exist "%COMPILADO%\build" rmdir /s /q "%COMPILADO%\build"
if exist "%COMPILADO%\dist" rmdir /s /q "%COMPILADO%\dist"
"%PY%" -m PyInstaller --noconfirm --clean --distpath "%COMPILADO%\dist" --workpath "%COMPILADO%\build" TabWon.spec
if errorlevel 1 ( echo Falha na compilação. & call :pausar & exit /b 1 )

echo.
set "DBC_EXE="
call :compilar_dbc
echo.
echo Compilando o loader (TabWon.exe)...
set "TABWON_SEM_PAUSA=1"
set "TABWON_LOADER_SAIDA=%COMPILADO%\loader"
call "loader\compilar_loader.bat"
if errorlevel 1 ( echo Falha ao compilar o loader. & call :pausar & exit /b 1 )
copy /y "%COMPILADO%\loader\TabWon.exe" "%SAIDA%\TabWon.exe" >nul

echo.
echo Juntando os arquivos do TabWon...
robocopy "TabWon_configs" "%SAIDA%\TabWon_configs" /E /XD .usuarios .cache_dbc .backups_consultas desinstalar __pycache__ /XF TabWon_logs.log TabWon_logs_sql.log TabWon_analises.json TabWon_cache_pasta.txt *.lock *.tmp *.lnk *.bak desktop.ini Thumbs.db /NFL /NDL /NJH /NJS /NP >nul
if errorlevel 8 ( echo Falha ao copiar a TabWon_configs. & call :pausar & exit /b 1 )
if defined DBC_EXE (
    copy /y "%DBC_EXE%" "%SAIDA%\TabWon_configs\TabWonDBC.exe" >nul
    if errorlevel 1 ( echo Falha ao copiar o TabWonDBC.exe compilado. & call :pausar & exit /b 1 )
)
if not exist "%SAIDA%\TabWon_configs\TabWonDBC.exe" echo Atenção: o TabWon_configs\TabWonDBC.exe ficou de fora; o gerar_instalador.bat vai precisar dele.
for %%A in (AVISO.md README.md TabWon_LEIA-ME.txt) do copy /y "%%A" "%SAIDA%\%%A" >nul
powershell -NoProfile -ExecutionPolicy Bypass -Command "$p = Join-Path $env:SAIDA 'TabWon_configs\TabWon_configs.ini'; if (Test-Path -LiteralPath $p) { $t = [IO.File]::ReadAllText($p); $t = [regex]::Replace($t, '(?m)^(\s*tabwin\s*=)[^#\r\n]*', '$1              '); [IO.File]::WriteAllText($p, $t, (New-Object Text.UTF8Encoding $false)) }"

echo.
echo Pronto! Foram gerados em Compilado\dist\TabWon:
echo   TabWon.exe               (loader: abre a tela de carregamento e o tabulador)
echo   TabWon_tabulador.exe
echo   TabWon_configs       (com o TabWonDBC.exe)
echo   TabWon_dependencias  (não mexer)
echo   AVISO.md, README.md e TabWon_LEIA-ME.txt
echo.
echo Deseja manter apenas o que importa?
echo   S = apaga o conteúdo antigo de "%DESTINO%", copia o novo para lá e apaga a pasta Compilado
echo   N = deixa tudo em Compilado\dist\TabWon
if /i "%TABWON_AUTOMATICO%"=="S" (
    echo Sua escolha [S/N]: S
    goto :copiar_destino
)
choice /c SN /n /m "Sua escolha [S/N]: "
if errorlevel 2 goto :manter

:copiar_destino
echo Apagando o conteúdo antigo de "%DESTINO%" e copiando o novo...
if not exist "%DESTINO%" mkdir "%DESTINO%"
set "INI_GUARDADO="
if exist "%DESTINO%\TabWon_configs\TabWon_configs.ini" (
    copy /y "%DESTINO%\TabWon_configs\TabWon_configs.ini" "%COMPILADO%\TabWon_configs.ini.guardado" >nul
    if not errorlevel 1 set "INI_GUARDADO=1"
)
robocopy "%SAIDA%" "%DESTINO%" /MIR /XF TabWon_configs.ini /NFL /NDL /NJH /NJS /NP >nul
if errorlevel 8 ( echo Falha ao copiar para "%DESTINO%". Feche o TabWon e tente de novo. A pasta Compilado foi mantida. & call :pausar & exit /b 1 )
if exist "%DESTINO%\TabWonDBC\" rmdir /s /q "%DESTINO%\TabWonDBC"
if defined INI_GUARDADO copy /y "%COMPILADO%\TabWon_configs.ini.guardado" "%DESTINO%\TabWon_configs\TabWon_configs.ini" >nul
cd /d "%AQUI%"
rmdir /s /q "%COMPILADO%" 2>nul
if exist "%COMPILADO%" echo Atenção: parte da pasta Compilado não pôde ser apagada; apague-a depois de fechar os programas que a usam.
echo.
echo Pronto! O TabWon compilado está em:
echo   %DESTINO%
echo Copie o conteúdo dessa pasta para onde ficam os DEFs e demais arquivos do TabWin.
call :pausar
exit /b 0

:preparar_venv
if not exist "%PY%" goto :criar_venv
if not exist "%VENV%\pyvenv.cfg" goto :venv_quebrado
if not exist "%VENV%\Scripts\activate.bat" goto :venv_quebrado
"%PY%" -c "import sys, venv, ensurepip" >nul 2>&1
if errorlevel 1 goto :venv_quebrado
exit /b 0

:venv_quebrado
echo O ambiente de compilação em Compilado\venv está incompleto ou foi criado com um Python
echo que não existe mais. Ele será apagado e criado de novo.

:criar_venv
if exist "%VENV%" rmdir /s /q "%VENV%" 2>nul
if exist "%VENV%" goto :venv_preso
set "BASE="
call :achar_python
if not defined BASE goto :sem_python
echo Criando ambiente limpo de compilação em Compilado\venv...
%BASE% -m venv "%VENV%"
if errorlevel 1 goto :venv_falhou
if not exist "%PY%" goto :venv_falhou
exit /b 0

:achar_python
call :testar_python py -3
if defined BASE exit /b 0
call :testar_python python
if defined BASE exit /b 0
for /d %%D in ("%LOCALAPPDATA%\Programs\Python\Python3*" "%ProgramFiles%\Python3*" "%SystemDrive%\Python3*") do (
    if exist "%%~D\python.exe" if not defined BASE call :testar_python "%%~D\python.exe"
)
exit /b 0

:testar_python
%* -c "import sys; sys.exit(0 if sys.version_info >= (3, 11) and sys.maxsize > 2**32 else 1)" >nul 2>&1
if not errorlevel 1 set "BASE=%*"
exit /b 0

:sem_python
echo.
echo Python 3.11 ou mais novo, de 64 bits, não foi encontrado neste computador.
echo Instale-o de https://www.python.org/downloads/ marcando "Add python.exe to PATH" e rode de novo.
echo O atalho "python" da Microsoft Store não serve: ele só abre a loja.
exit /b 1

:venv_preso
echo.
echo Não foi possível apagar a pasta Compilado\venv. Feche os programas que possam estar usando
echo essa pasta, apague-a à mão e rode de novo.
exit /b 1

:venv_falhou
echo.
echo Não foi possível criar o ambiente de compilação com %BASE%.
echo Reinstale o Python de https://www.python.org/downloads/ e rode de novo.
exit /b 1

:compilar_dbc
if not exist "TabWonDBC\TabWonDBC.csproj" (
    echo Pasta TabWonDBC não encontrada: será usado o TabWon_configs\TabWonDBC.exe que já existir.
    exit /b 0
)
where dotnet >nul 2>&1
if errorlevel 1 (
    echo Atenção: o .NET 8 SDK não está instalado; o TabWonDBC não foi compilado.
    echo Será usado o TabWon_configs\TabWonDBC.exe que já existir.
    exit /b 0
)
echo Compilando o conversor (TabWonDBC.exe) a partir de uma cópia da pasta TabWonDBC...
set "DOTNET_CLI_TELEMETRY_OPTOUT=1"
set "DOTNET_NOLOGO=1"
set "DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1"
if exist "%COMPILADO%\TabWonDBC_fonte" rmdir /s /q "%COMPILADO%\TabWonDBC_fonte"
if exist "%COMPILADO%\TabWonDBC_saida" rmdir /s /q "%COMPILADO%\TabWonDBC_saida"
robocopy "TabWonDBC" "%COMPILADO%\TabWonDBC_fonte" /E /XD bin obj .vs .git /NFL /NDL /NJH /NJS /NP >nul
if errorlevel 8 ( echo Atenção: falha ao copiar a pasta TabWonDBC; será usado o TabWonDBC.exe que já existir. & exit /b 0 )
dotnet publish "%COMPILADO%\TabWonDBC_fonte\TabWonDBC.csproj" -c Release -o "%COMPILADO%\TabWonDBC_saida" --nologo
if errorlevel 1 ( echo Atenção: falha ao compilar o TabWonDBC; será usado o TabWonDBC.exe que já existir. & exit /b 0 )
if not exist "%COMPILADO%\TabWonDBC_saida\TabWonDBC.exe" ( echo Atenção: o TabWonDBC.exe não foi gerado; será usado o que já existir. & exit /b 0 )
set "DBC_EXE=%COMPILADO%\TabWonDBC_saida\TabWonDBC.exe"
echo TabWonDBC.exe compilado. A pasta TabWonDBC original não foi alterada.
exit /b 0

:manter
echo.
echo Os arquivos continuam em Compilado\dist\TabWon.
echo Copie os executáveis e as referidas pastas para onde ficam os DEFs e demais arquivos do TabWin.
pause
exit /b 0

:pausar
if /i "%TABWON_AUTOMATICO%"=="S" exit /b 0
pause
exit /b 0
