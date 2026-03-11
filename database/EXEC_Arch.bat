@echo off
echo.
set vBaseDatosSQL=losar_dev
set vInstanciaBD=DESKTOP-OKBK51D\DEV02
set vUsuarioBD=SA
set vClaveBD=85796847
echo.
set vRutaArchivos=%~dp0
set vRutaArchivos="%vRutaArchivos%\patches\*.sql"
set /a vCount=0
echo.
color 07
echo --//-----------------------------------------------------------------------//--
echo.
echo           * EJECUTANDO LOS SCRIPTS EN LA RUTA ESPECIFICADA *
echo.
echo            [%vRutaArchivos%]
echo.
echo --//-----------------------------------------------------------------------//--
echo.
Ping -n 2 localhost >NUL
echo.
echo --//-----------------------------------------------------------------------//--
echo --//-----------------------------------------------------------------------//--
echo.
for %%f in ("%vRutaArchivos%") do (
  echo.
  echo [] Archivo: %%~nf
  SQLCMD -S %vInstanciaBD% -d %vBaseDatosSQL% -U %vUsuarioBD% -P %vClaveBD% -i "%%f"
  echo.
  Ping -n 1 localhost >NUL
)
echo.
echo --//-----------------------------------------------------------------------//--
echo --//-----------------------------------------------------------------------//--
echo.
Ping -n 2 localhost >NUL
color 3F
echo.
echo --//-----------------------------------------------------------------------//--
echo.
echo              *  PROCESO TERMINADO SCRIPTS *
echo.
echo --//-----------------------------------------------------------------------//--
pause