$ErrorActionPreference = 'Stop'
if ([string]::IsNullOrWhiteSpace($env:SLRAMS_TEST_CONNECTION)) {
    throw 'Set SLRAMS_TEST_CONNECTION to a fresh disposable MySQL database named slrams_test_... .'
}
$projectRoot = Split-Path -Parent $PSScriptRoot
$buildTool = Join-Path ${env:ProgramFiles} 'Microsoft Visual Studio/18/Community/MSBuild/Current/Bin/MSBuild.exe'
Push-Location $projectRoot
try {
    & $buildTool SubjectLoadingandandRoomAssignmentMonitoringSystem.sln /t:Build /p:Configuration=Debug '/p:Platform=Any CPU' /v:quiet /nologo
    if ($LASTEXITCODE -ne 0) { throw 'Application build failed.' }
    $outputDirectory = (Resolve-Path 'bin/Debug').Path
    $testExe = Join-Path $outputDirectory 'DepartmentProgramsRegression.exe'
    $references = @((Join-Path $outputDirectory 'SubjectLoadingandandRoomAssignmentMonitoringSystem.exe')) +
        @(Get-ChildItem -LiteralPath $outputDirectory -Filter '*.dll' | Select-Object -ExpandProperty FullName)
    $compilerArgs = @('/nologo', ('/out:' + $testExe), '/r:System.Data.dll', '/r:System.Configuration.dll',
        '/r:System.Windows.Forms.dll', '/r:System.Drawing.dll') +
        @($references | ForEach-Object { '/r:' + $_ }) + @((Join-Path $PSScriptRoot 'DepartmentProgramsRegression.cs'))
    & (Join-Path $env:WINDIR 'Microsoft.NET/Framework64/v4.0.30319/csc.exe') @compilerArgs
    if ($LASTEXITCODE -ne 0) { throw 'Department/program test compilation failed.' }
    [xml]$testConfiguration = Get-Content -LiteralPath (Join-Path $outputDirectory 'SubjectLoadingandandRoomAssignmentMonitoringSystem.exe.config')
    $testConfiguration.configuration.connectionStrings.add.connectionString = $env:SLRAMS_TEST_CONNECTION
    $testConfiguration.Save($testExe + '.config')
    & $testExe
    if ($LASTEXITCODE -ne 0) { throw 'Department/program checks failed.' }
}
finally { Pop-Location }
