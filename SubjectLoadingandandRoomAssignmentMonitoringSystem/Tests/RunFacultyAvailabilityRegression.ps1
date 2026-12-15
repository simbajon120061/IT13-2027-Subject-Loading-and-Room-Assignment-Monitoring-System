$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path -Parent $PSScriptRoot
$buildTool = Join-Path ${env:ProgramFiles} 'Microsoft Visual Studio/18/Community/MSBuild/Current/Bin/MSBuild.exe'
if (-not (Test-Path -LiteralPath $buildTool)) {
    $buildTool = (Get-Command MSBuild.exe -ErrorAction Stop).Source
}
Push-Location $projectRoot
try {
    & $buildTool SubjectLoadingandandRoomAssignmentMonitoringSystem.sln /t:Build /p:Configuration=Debug '/p:Platform=Any CPU' /v:quiet /nologo
    if ($LASTEXITCODE -ne 0) { throw 'Application build failed.' }
    $outputDirectory = (Resolve-Path 'bin/Debug').Path
    $testExe = Join-Path $outputDirectory 'FacultyAvailabilityRegression.exe'
    $application = Join-Path $outputDirectory 'SubjectLoadingandandRoomAssignmentMonitoringSystem.exe'
    $source = Join-Path $PSScriptRoot 'FacultyAvailabilityRegression.cs'
    & (Join-Path $env:WINDIR 'Microsoft.NET/Framework64/v4.0.30319/csc.exe') /nologo "/out:$testExe" "/r:$application" /r:System.Windows.Forms.dll /r:System.Drawing.dll $source
    if ($LASTEXITCODE -ne 0) { throw 'Faculty availability test compilation failed.' }
    & $testExe
    if ($LASTEXITCODE -ne 0) { throw 'Faculty availability regression checks failed.' }
}
finally { Pop-Location }
