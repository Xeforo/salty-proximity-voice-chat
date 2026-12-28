@echo off
cd /d "%~dp0"
if not exist settings.json (
  copy settings.example.json settings.json
  start /wait notepad settings.json
)
if not exist node_modules\opus-decoder\package.json call npm ci --ignore-scripts
if errorlevel 1 goto done
node index.js
:done
pause
