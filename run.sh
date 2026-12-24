#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
export ASPNETCORE_ENVIRONMENT=Development
dotnet run --project BloomCare.csproj --no-launch-profile --urls http://127.0.0.1:5080
