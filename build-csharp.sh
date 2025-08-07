#!/bin/bash

# AAF SDK C# Build Script

echo "Building AAF SDK C# Implementation..."
echo "===================================="

cd "$(dirname "$0")/src/dotnet"

# Restore packages
echo "Restoring NuGet packages..."
dotnet restore

# Build solution
echo "Building solution..."
dotnet build --configuration Release

# Run tests
echo "Running tests..."
dotnet test --no-build --configuration Release

# Run examples (with timeout to avoid hanging on input)
echo "Running examples..."
echo "q" | timeout 10 dotnet run --project AAF.Examples --configuration Release --no-build || true

echo ""
echo "Build completed successfully!"
echo ""
echo "To run examples manually:"
echo "  cd src/dotnet && dotnet run --project AAF.Examples"
echo ""
echo "To run tests manually:"
echo "  cd src/dotnet && dotnet test"