$ErrorActionPreference = 'Stop'
if ([string]::IsNullOrWhiteSpace($env:SLRAMS_TEST_CONNECTION)) {
    throw 'Set SLRAMS_TEST_CONNECTION to an empty disposable MySQL database named slrams_test_... .'
}

$projectRoot = Split-Path -Parent $PSScriptRoot
$buildTool = Join-Path ${env:ProgramFiles} 'Microsoft Visual Studio/18/Community/MSBuild/Current/Bin/MSBuild.exe'
if (-not (Test-Path -LiteralPath $buildTool)) {
    $buildTool = (Get-Command MSBuild.exe -ErrorAction Stop).Source
}
Push-Location $projectRoot
try {
    & $buildTool SubjectLoadingandandRoomAssignmentMonitoringSystem.sln /t:Build /p:Configuration=Debug '/p:Platform=Any CPU' /v:minimal /nologo
    if ($LASTEXITCODE -ne 0) { throw 'Application build failed.' }
    $outputDirectory = (Resolve-Path 'bin/Debug').Path
    $testExe = Join-Path $outputDirectory 'MySqlIntegration.exe'
    $references = @((Resolve-Path 'bin/Debug/SubjectLoadingandandRoomAssignmentMonitoringSystem.exe').Path) +
        @(Get-ChildItem -LiteralPath $outputDirectory -Filter '*.dll' | Select-Object -ExpandProperty FullName)
    $compilerArgs = @('/nologo', ('/out:' + $testExe), '/r:System.Data.dll', '/r:System.Configuration.dll') +
        @($references | ForEach-Object { '/r:' + $_ }) + @((Resolve-Path 'Tests/MySqlIntegration.cs').Path)
    & (Join-Path $env:WINDIR 'Microsoft.NET/Framework64/v4.0.30319/csc.exe') @compilerArgs
    if ($LASTEXITCODE -ne 0) { throw 'Integration test compilation failed.' }
    [xml]$testConfiguration = Get-Content -LiteralPath (Join-Path $outputDirectory 'SubjectLoadingandandRoomAssignmentMonitoringSystem.exe.config')
    $testConfiguration.configuration.connectionStrings.add.connectionString = $env:SLRAMS_TEST_CONNECTION
    $testConfiguration.Save($testExe + '.config')
    & $testExe
    if ($LASTEXITCODE -ne 0) { throw 'MySQL integration verification failed.' }
    $regressionExe = Join-Path $outputDirectory 'RequirementsRegression.exe'
    $regressionArgs = @('/nologo', ('/out:' + $regressionExe), '/r:System.Data.dll', '/r:System.Configuration.dll', '/r:System.Windows.Forms.dll', '/r:System.Drawing.dll') +
        @($references | ForEach-Object { '/r:' + $_ }) + @((Resolve-Path 'Tests/RequirementsRegression.cs').Path)
    & (Join-Path $env:WINDIR 'Microsoft.NET/Framework64/v4.0.30319/csc.exe') @regressionArgs
    if ($LASTEXITCODE -ne 0) { throw 'Requirement regression compilation failed.' }
    $testConfiguration.Save($regressionExe + '.config')
    & $regressionExe
    if ($LASTEXITCODE -ne 0) { throw 'PDF requirement regression verification failed.' }
}
finally { Pop-Location }
