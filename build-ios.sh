#!/usr/bin/env bash
# 在 macOS 上本地构建未签名 IPA（需要 Xcode + .NET 10 SDK + maui-ios workload）
set -euo pipefail
cd "$(dirname "$0")"

dotnet workload install maui-ios

dotnet publish HeCai/HeCai.csproj \
  -f net10.0-ios \
  -c Release \
  -p:RuntimeIdentifier=ios-arm64 \
  -p:CodesignKey="" \
  -p:CodesignProvision="" \
  -p:CodesignEntitlements="" \
  -p:EnableCodeSigning=false \
  -p:ArchiveOnBuild=false

APP=$(find HeCai/bin/Release/net10.0-ios -name "*.app" -maxdepth 4 -type d | head -n 1)
rm -rf Payload HeCai-unsigned.ipa
mkdir -p Payload
cp -R "$APP" Payload/
zip -qry HeCai-unsigned.ipa Payload
echo "OK -> $(pwd)/HeCai-unsigned.ipa"
