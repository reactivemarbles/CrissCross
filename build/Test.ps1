#requires -Version 7.0

param(
    [string]$Configuration = 'Release',
    [string]$ResultsDirectory = 'TestResults'
)

$ErrorActionPreference = 'Stop'
& (Join-Path $PSScriptRoot 'ValidateFiles.ps1')
$sourceDirectory = [System.IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../src'))
$resultsPath = [System.IO.Path]::GetFullPath($ResultsDirectory, $sourceDirectory)
$testProjects = @(Get-ChildItem -LiteralPath (Join-Path $sourceDirectory 'tests') -Recurse -File -Filter '*.Tests.csproj' | Sort-Object FullName)
if ($testProjects.Count -eq 0) {
    throw 'No test projects were found under src/tests.'
}

Push-Location $sourceDirectory
try {
    foreach ($testProject in $testProjects) {
        if (-not $IsWindows -and $testProject.BaseName -in @('CrissCross.WinUI.Tests', 'CrissCross.WinUI.Reactive.Tests')) {
            Write-Host 'Skipping native WinUI tests: the Windows App SDK runtime requires Windows.'
            continue
        }

        Write-Host "Running $($testProject.BaseName)"
        $projectResultsPath = Join-Path $resultsPath $testProject.BaseName
        $started = [DateTime]::UtcNow
        dotnet test --project $testProject.FullName `
            --configuration $Configuration `
            -p:AvaloniaXamlIlCompactHelperNames=false `
            --max-parallel-test-modules 1 `
            --minimum-expected-tests 1 `
            --coverage `
            --coverage-output-format cobertura `
            --results-directory $projectResultsPath
        if ($LASTEXITCODE -ne 0) {
            throw "Tests failed for $($testProject.BaseName) with exit code $LASTEXITCODE."
        }

        $coverageFiles = @(Get-ChildItem -LiteralPath $projectResultsPath -File -Filter '*.cobertura.xml' |
            Where-Object { $_.LastWriteTimeUtc -ge $started })
        if ($coverageFiles.Count -eq 0) {
            throw "No coverage report was produced for $($testProject.BaseName)."
        }

        foreach ($coverageFile in $coverageFiles) {
            [xml]$coverage = Get-Content -LiteralPath $coverageFile.FullName -Raw
            if ($coverage.SelectNodes('/coverage/packages/package/classes/class/lines/line').Count -eq 0) {
                throw "Coverage report contains no production source lines: $($coverageFile.FullName)"
            }
        }
    }
}
finally {
    Pop-Location
}
