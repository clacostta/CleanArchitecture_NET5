#!/usr/bin/env bash
set -euo pipefail

dotnet restore CleanArchitecture_NET5.sln
dotnet build CleanArchitecture_NET5.sln --no-restore
dotnet test CleanArchitecture_NET5.sln --no-build
