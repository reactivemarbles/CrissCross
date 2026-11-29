#requires -Version 7.0

param(
    [string]$RepositoryRoot = (Join-Path $PSScriptRoot '..')
)

$ErrorActionPreference = 'Stop'
$root = [System.IO.Path]::GetFullPath($RepositoryRoot)
$startInfo = [System.Diagnostics.ProcessStartInfo]::new('git')
$startInfo.WorkingDirectory = $root
$startInfo.UseShellExecute = $false
$startInfo.RedirectStandardOutput = $true
$startInfo.RedirectStandardError = $true
$startInfo.StandardOutputEncoding = [System.Text.Encoding]::UTF8
foreach ($argument in @('ls-files', '--cached', '--others', '--exclude-standard', '-z')) {
    $startInfo.ArgumentList.Add($argument)
}

$process = [System.Diagnostics.Process]::Start($startInfo)
try {
    $outputTask = $process.StandardOutput.ReadToEndAsync()
    $errorTask = $process.StandardError.ReadToEndAsync()
    $process.WaitForExit()
    $output = $outputTask.GetAwaiter().GetResult()
    $errorOutput = $errorTask.GetAwaiter().GetResult()
    if ($process.ExitCode -ne 0) {
        throw "Could not list repository files: $errorOutput"
    }
}
finally {
    $process.Dispose()
}

$emptyFiles = @(
    foreach ($relativePath in $output.Split([char]0, [System.StringSplitOptions]::RemoveEmptyEntries)) {
        $path = Join-Path $root $relativePath
        if (-not [System.IO.File]::Exists($path)) {
            continue
        }

        $file = [System.IO.FileInfo]::new($path)
        if ($file.Length -eq 0 -or ($file.Extension -eq '.cs' -and [string]::IsNullOrWhiteSpace([System.IO.File]::ReadAllText($path)))) {
            $relativePath
        }
    }
)

if ($emptyFiles.Count -gt 0) {
    throw "Empty files are not allowed; delete them or add meaningful content:`n$($emptyFiles -join "`n")"
}

Write-Host 'No empty repository files found.'
