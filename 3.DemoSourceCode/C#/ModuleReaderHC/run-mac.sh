#!/bin/bash

# RFID Module Reader - Mac Run Script
# This script builds and runs the application on Mac

set -e

echo "🚀 RFID Module Reader - Mac Edition"
echo "===================================="
echo ""

# Check if .NET SDK is installed
if ! command -v dotnet &> /dev/null; then
    echo "❌ .NET SDK not found!"
    echo "📦 Installing .NET 8 SDK..."
    brew install dotnet@8
    
    # Add to PATH
    export PATH="/opt/homebrew/opt/dotnet@8/bin:$PATH"
    export DOTNET_ROOT="/opt/homebrew/opt/dotnet@8/libexec"
    
    echo "✅ .NET SDK installed!"
fi

# Set .NET path if needed
export PATH="/opt/homebrew/opt/dotnet@8/bin:$PATH"
export DOTNET_ROOT="/opt/homebrew/opt/dotnet@8/libexec"

# Navigate to project directory
cd "$(dirname "$0")/TestReaderLib"

echo "🔨 Building application..."
dotnet build -c Release

if [ $? -eq 0 ]; then
    echo ""
    echo "✅ Build successful!"
    echo ""
    echo "▶️  Starting application..."
    echo ""
    dotnet run --project ModuleReader.csproj
else
    echo ""
    echo "❌ Build failed!"
    exit 1
fi

