#!/usr/bin/env bash
set -euo pipefail
ulimit -c 0

cd /spike
export LC_ALL=C
dotnet --version
uname -sm
cat /etc/os-release

native_dependencies=$(ldd runtimes/linux-x64/native/Magick.Native-Q8-x64.dll.so)
printf '%s\n' "$native_dependencies"
if [[ "$native_dependencies" == *"not found"* ]]; then
  exit 1
fi

if [[ -f /sys/fs/cgroup/memory.max ]]; then
  printf 'Container memory limit (B): '
  cat /sys/fs/cgroup/memory.max
  printf 'CPU quota and period (us): '
  cat /sys/fs/cgroup/cpu.max
fi

fixture_directory=$(mktemp -d)
spike=RecipeBook.LinuxImageSpike.dll
timeout --kill-after=5s 45s dotnet "$spike" prepare "$fixture_directory"
cp pattern.heic "$fixture_directory"
timeout --kill-after=5s 45s dotnet "$spike" verify "$fixture_directory"

for fixture in pattern.jpg pattern.png pattern.webp pattern.heic; do
  timeout --kill-after=5s 45s dotnet "$spike" measure "$fixture_directory" "$fixture"
done
