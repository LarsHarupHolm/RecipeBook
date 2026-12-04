$ErrorActionPreference = 'Stop'

$repository = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
$app = Join-Path $PSScriptRoot 'bin/Release/net10.0/RecipeBook.LocalIntegrationSpike.dll'
if (-not (Test-Path -LiteralPath $app -PathType Leaf)) {
  throw 'Build the spike in Release before starting verification.'
}

$project = 'recipebook-m101-' + [Guid]::NewGuid().ToString('N')
$composeArgs = @(
  '--context', 'desktop-linux', 'compose', '--project-name', $project,
  '--file', (Join-Path $repository 'compose.yaml'),
  '--file', (Join-Path $PSScriptRoot 'compose.override.yaml')
)
$previousSqlPassword = $env:MSSQL_SA_PASSWORD
$previousAzuriteAccounts = $env:RECIPEBOOK_M101_AZURITE_ACCOUNTS
$random = [Security.Cryptography.RandomNumberGenerator]::Create()
$sqlBytes = [byte[]]::new(32)
$blobBytes = [byte[]]::new(64)
$stackRequested = $false

try {
  $random.GetBytes($sqlBytes)
  $random.GetBytes($blobBytes)
  $env:MSSQL_SA_PASSWORD = 'Aa1!' + [Convert]::ToBase64String($sqlBytes)
  $env:RECIPEBOOK_M101_AZURITE_ACCOUNTS = 'm101smoke:' + [Convert]::ToBase64String($blobBytes)

  docker @composeArgs config --quiet
  if ($LASTEXITCODE -ne 0) {
    throw 'Compose configuration validation failed.'
  }

  Write-Output "Starting disposable Compose project $project."
  $stackRequested = $true
  docker @composeArgs up --detach --wait --wait-timeout 120
  if ($LASTEXITCODE -ne 0) {
    throw 'The disposable services did not become healthy. Check Docker Desktop and loopback ports 1433 and 10000.'
  }

  dotnet $app
  if ($LASTEXITCODE -ne 0) {
    throw 'The local integration spike failed.'
  }
}
finally {
  try {
    if ($stackRequested) {
      docker @composeArgs down --volumes
      if ($LASTEXITCODE -ne 0) {
        Write-Error "Cleanup failed for Compose project $project. See the spike README."
      }
    }
  }
  finally {
    $env:MSSQL_SA_PASSWORD = $previousSqlPassword
    $env:RECIPEBOOK_M101_AZURITE_ACCOUNTS = $previousAzuriteAccounts
    $random.Dispose()
  }
}
