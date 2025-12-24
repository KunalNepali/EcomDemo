#!/bin/bash
cd ~/Desktop/EcommerceDemo

echo "Killing existing processes..."
pkill -f "dotnet" 2>/dev/null || true

echo "Cleaning temp files..."
rm -rf bin obj 2>/dev/null

echo "Starting application directly..."
DOTNET_CLI_TELEMETRY_OPTOUT=1 \
ASPNETCORE_ENVIRONMENT=Development \
dotnet run --configuration Release --no-build --no-restore
