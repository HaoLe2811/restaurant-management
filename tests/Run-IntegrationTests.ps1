param([string]$Server = 'localhost')
$ErrorActionPreference = 'Stop'
Set-Location (Split-Path $PSScriptRoot -Parent)
$testDatabase = 'RestaurantManagement_Test_' + (Get-Date -Format 'yyyyMMddHHmmss')
$env:RESTAURANT_DB = "Data Source=$Server;Initial Catalog=$testDatabase;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=5"
Add-Type -AssemblyName System.Data
function Invoke-Script([string]$Path) {
    $sql = [IO.File]::ReadAllText((Join-Path (Get-Location) $Path)).Replace('RestaurantManagement', $testDatabase)
    $cn = New-Object System.Data.SqlClient.SqlConnection "Data Source=$Server;Initial Catalog=master;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=5"
    try {
        $cn.Open()
        foreach ($batch in [regex]::Split($sql, '(?im)^GO\s*$')) {
            if (-not [string]::IsNullOrWhiteSpace($batch)) {
                $cmd = $cn.CreateCommand(); $cmd.CommandText = $batch
                [void]$cmd.ExecuteNonQuery(); $cmd.Dispose()
            }
        }
    } finally { $cn.Dispose() }
}
Invoke-Script 'database/RestaurantManagement.sql'
Invoke-Script 'database/002_TaiKhoan.sql'
$build = 'C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe'
& $build RestaurantManagement.sln /t:Build /p:Configuration=Debug /v:minimal /nologo
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
$out = 'RestaurantManagement.GUI\bin\Debug'
$refs = @('System.dll','System.Core.dll','System.Data.dll','System.Windows.Forms.dll','System.Drawing.dll')
$refs += @('DTO','DAL','BLL') | ForEach-Object { "$out\RestaurantManagement.$_.dll" }
$refs += "$out\RestaurantManagement.GUI.exe"
$argsCsc = @('/nologo','/out:RestaurantManagement.GUI\bin\Debug\IntegrationTests.exe')
$argsCsc += $refs | ForEach-Object { '/r:' + $_ }
$argsCsc += 'tests\IntegrationTests.cs'
$argsCsc += 'tests\GoiMonTests.cs'
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" @argsCsc
if ($LASTEXITCODE -ne 0) { throw 'Test compile failed' }
& "$out\IntegrationTests.exe"
if ($LASTEXITCODE -ne 0) { throw 'Tests failed' }
Write-Output "Isolated test database retained for inspection: $testDatabase"
