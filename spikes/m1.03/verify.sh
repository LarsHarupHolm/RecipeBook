#!/usr/bin/env bash
set -euo pipefail
ulimit -c 0

cd /spike
export LC_ALL=C
dotnet --version
uname -sm
cat /etc/os-release

for library in runtimes/linux-x64/native/libquestpdf_{skia,qpdf}.so; do
  printf '\n%s\n' "$library"
  native_dependencies=$(ldd "$library")
  printf '%s\n' "$native_dependencies"
  if [[ "$native_dependencies" == *'not found'* ]]; then
    exit 1
  fi
done

if [[ -f /sys/fs/cgroup/memory.max ]]; then
  printf 'Container memory limit (B): '
  cat /sys/fs/cgroup/memory.max
  printf 'CPU quota and period (us): '
  cat /sys/fs/cgroup/cpu.max
fi

timeout --kill-after=5s 45s dotnet RecipeBook.LinuxPdfSpike.dll /output/recipe.pdf
