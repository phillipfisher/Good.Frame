#!/usr/bin/env bash
# Packs Good.Frame into artifacts/packages. Run ../Good.Family/eng/pack.sh first. Nothing is published.
set -euo pipefail
cd "$(dirname "$0")/.."
version=$(sed -n 's/.*<Version>\(.*\)<\/Version>.*/\1/p' Directory.Build.props)
rm -f artifacts/packages/Good.Frame."$version".nupkg
dotnet pack src/Good.Frame -c Release -o artifacts/packages -v q "$@"
rm -rf "${NUGET_PACKAGES:-$HOME/.nuget/packages}/good.frame/$version"
ls -l artifacts/packages
