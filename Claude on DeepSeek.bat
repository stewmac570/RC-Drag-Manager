@echo off
setlocal
title Claude Code - DeepSeek

set "KEYFILE=%USERPROFILE%\.deepseek\api-key.txt"
if not exist "%KEYFILE%" (
  echo.
  echo No DeepSeek key found at: %KEYFILE%
  echo Put the key in that file on one line, save it, then run this again.
  echo.
  pause
  exit /b 1
)
set /p DEEPSEEK_KEY=<"%KEYFILE%"

set "ANTHROPIC_BASE_URL=https://api.deepseek.com/anthropic"
set "ANTHROPIC_AUTH_TOKEN=%DEEPSEEK_KEY%"
set "ANTHROPIC_MODEL=deepseek-v4-pro"
set "ANTHROPIC_DEFAULT_OPUS_MODEL=deepseek-v4-pro"
set "ANTHROPIC_DEFAULT_SONNET_MODEL=deepseek-flash"
set "ANTHROPIC_DEFAULT_HAIKU_MODEL=deepseek-flash"
set "CLAUDE_CODE_SUBAGENT_MODEL=deepseek-flash"
set "CLAUDE_CODE_EFFORT_LEVEL=max"
set "CLAUDE_CODE_DISABLE_NONESSENTIAL_TRAFFIC=1"

set "STARTDIR=%~1"
if "%STARTDIR%"=="" set "STARTDIR=%~dp0"
cd /d "%STARTDIR%"

echo Claude Code on DeepSeek. Big model: deepseek-v4-pro. Cheap model: deepseek-flash.
echo Folder: %CD%
echo In the session, /model opus is the big one, /model sonnet is the cheap one.
echo.
call claude
endlocal
