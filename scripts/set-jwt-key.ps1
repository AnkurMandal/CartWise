# Creates a random JWT signing key and saves it in .NET user secrets on this computer.
# Run once after cloning. Running it again makes a new key, which logs everyone out.

$bytes = New-Object byte[] 64
$generator = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$generator.GetBytes($bytes)
$generator.Dispose()

$project = Join-Path $PSScriptRoot '..\backend\CartWise.Api'
dotnet user-secrets set 'Jwt:Key' ([Convert]::ToBase64String($bytes)) --project $project | Out-Null

if ($LASTEXITCODE -eq 0) { Write-Host 'JWT key saved to user secrets.' }
else { Write-Host 'Could not save the JWT key.'; exit 1 }
