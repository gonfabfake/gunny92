@echo off
setlocal
REM Rebuild consortion asset library SWF from FFDec-exported script assets.
REM Prep: copy exports\scripts\scripts\asset -> src\asset and exports\scripts\_assets -> src\_assets
set FLEX_BIN=C:\flex_sdk_4.16.1\bin
set SRC=src
set OUT=out
if not exist "%OUT%" mkdir "%OUT%"

REM Entry: compile all asset classes by generating a manifest-like include; simplest is to include sources.
REM Adjust -source-path and add -include-classes/-includes as needed for your SDK/project.
"%FLEX_BIN%\mxmlc.bat" ^
  -source-path="%SRC%" ^
  -output="%OUT%\consortion_assets.swf" ^
  -static-link-runtime-shared-libraries=true ^
  -target-player=11.1 ^
  -swf-version=14 ^
  -default-size 800 600 ^
  "%SRC%\AssetLibraryMain.as"
if errorlevel 1 (
  echo Build failed. See notes in README.txt (you may need to create AssetLibraryMain.as that references asset.* or use compc/include-sources).
  exit /b 1
)
echo Built %OUT%\consortion_assets.swf
endlocal
