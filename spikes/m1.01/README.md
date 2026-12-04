# M1.01 local integration spike

This opt-in executable exercises a Blazor Interactive Server event against local SQL Server and Azurite. It lives outside `RecipeBook.slnx`, has no project references, and is excluded from publishing and ordinary CI. The RecipeBook application does not load it. The spike uses a dynamic loopback Kestrel port, ephemeral Data Protection and synthetic data. Its page is a diagnostic control for Playwright.

## Reproduce on Windows

Use the SDK from `global.json` and Docker Desktop in Linux container mode with the `desktop-linux` context on an x64 host. Loopback ports `1433` and `10000` must be free. If the regular RecipeBook stack occupies them, stop it while running the spike. The spike uses the image versions and service definitions in the repository Compose file. Starting the stack accepts the SQL Server Developer edition license.

From the repository root in PowerShell, restore and build the executable, then install Playwright's pinned Chromium headless shell into the ignored browser cache.

```powershell
dotnet restore spikes/m1.01/RecipeBook.LocalIntegrationSpike.csproj --locked-mode
dotnet build spikes/m1.01/RecipeBook.LocalIntegrationSpike.csproj --configuration Release --no-restore
$env:PLAYWRIGHT_BROWSERS_PATH = Join-Path (Get-Location).Path 'artifacts/playwright-browsers'
powershell.exe -NoProfile -File spikes/m1.01/bin/Release/net10.0/playwright.ps1 install chromium --only-shell
powershell.exe -NoProfile -File spikes/m1.01/Verify.ps1
```

If the execution policy rejects the generated Playwright script, use the Playwright .NET installer API with the same cache and then run `Verify.ps1` from a PowerShell session authorized to run the repository script.

```powershell
$installer = (Resolve-Path spikes/m1.01/bin/Release/net10.0/Microsoft.Playwright.dll).Path
$env:PLAYWRIGHT_DRIVER_SEARCH_PATH = Split-Path -Parent $installer
[Reflection.Assembly]::Load([IO.File]::ReadAllBytes($installer)) | Out-Null
if ([Microsoft.Playwright.Program]::Main(@('install', 'chromium', '--only-shell')) -ne 0) {
  throw 'Playwright could not install Chromium.'
}
```

The runner validates Compose, starts a uniquely named project, waits for both services to be healthy and runs Chromium against real Kestrel. Playwright checks the `/_blazor` WebSocket and activates the Danish button with the keyboard on desktop in light mode and by touch in a mobile-sized dark mode viewport. Each event inserts a row and queries it from a separate EF Core context. The same event uploads synthetic bytes to a private container, downloads and compares the bytes, and then sends a credential-free GET to the identical blob. Success requires the localized status to appear after server confirmation and the anonymous GET to return HTTP `403`.

## Isolation and cleanup

Each invocation uses fresh SQL and Azurite volumes and generates a temporary SQL password and Azurite account key in process memory. The Compose overlay passes only the generated account to Azurite. The executable constructs local client settings in memory and prints checks, status codes and exception types. SQL uses a dedicated synthetic database, local `sa` and encrypted transport with trust of the container's local certificate. The schema is created by the spike only inside its fresh SQL volume. Docker administrators can inspect the disposable container environment while the stack exists.

The runner uses `docker compose down --volumes` on its exact project in `finally`, including after a failed test. This removes its service containers, network and volumes. Browser and Kestrel resources are disposed by the executable. The two process environment settings are restored. The ignored build and browser caches can be reused.

If the runner was force-stopped, use the exact `recipebook-m101-…` project name it printed. In a separate PowerShell session, run the following from the repository root. The two placeholders satisfy Compose interpolation during teardown.

```powershell
$project = Read-Host 'Exact disposable recipebook-m101 project name from the run'
if ($project -notmatch '^recipebook-m101-[0-9a-f]{32}$') { throw 'Invalid spike project name.' }
$env:MSSQL_SA_PASSWORD = 'unused-for-teardown'
$env:RECIPEBOOK_M101_AZURITE_ACCOUNTS = 'unused-for-teardown'
docker --context desktop-linux compose --project-name $project --file compose.yaml `
  --file spikes/m1.01/compose.override.yaml down --volumes
```

The local result covers the Interactive Server and SDK integration path with the pinned Compose images. Production Identity, Azure SQL and Blob Storage permissions, migrations, Azure networking and physical mobile devices are outside this spike.
