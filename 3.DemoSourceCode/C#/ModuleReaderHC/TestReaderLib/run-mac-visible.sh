#!/bin/bash

# Script to run ModuleReader with proper Mac GUI support

cd "$(dirname "$0")"

export PATH="/opt/homebrew/opt/dotnet@8/bin:$PATH"
export DOTNET_ROOT="/opt/homebrew/opt/dotnet@8/libexec"

# Ensure we're not running headless
unset DISPLAY

echo "Starting RFID Module Reader..."
echo "If window doesn't appear, check console output below"
echo ""

# Run with explicit output
dotnet run 2>&1

echo ""
echo "Application exited with code: $?"

