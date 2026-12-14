#!/usr/bin/env bash
set -e

curl -sSL https://dot.net/v1/dotnet-install.sh > dotnet-install.sh
chmod +x dotnet-install.sh
./dotnet-install.sh -c 10.0 -InstallDir ./dotnet10
./dotnet10/dotnet --version

./dotnet10/dotnet publish ./QOL_Upper_App_New/QOL_Upper_App_New.csproj -c Release -o output