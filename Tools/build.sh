#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."
: "${UNITY_EDITOR:?Defina UNITY_EDITOR com o caminho do executável Unity 6000.6.7f1 com Android Build Support}"
mkdir -p Builds
"$UNITY_EDITOR" -batchmode -quit -projectPath "$PWD" -executeMethod Cosmic.Editor.ProjectBuilder.Build -logFile "$PWD/Builds/unity-build.log"
test -s Builds/AR_SistemaSolar.apk
sha256sum Builds/AR_SistemaSolar.apk > Builds/SHA256SUMS
