#requires -Version 7.0

$ErrorActionPreference = 'Stop'
$fixture = Join-Path ([System.IO.Path]::GetTempPath()) "CrissCross-ValidateFiles-$([guid]::NewGuid().ToString('N'))"
$validator = Join-Path $PSScriptRoot 'ValidateFiles.ps1'
[System.IO.Directory]::CreateDirectory($fixture) | Out-Null
try {
    git -C $fixture init -q
    if ($LASTEXITCODE -ne 0) {
        throw 'Failed to initialize the validator test repository.'
    }

    [System.IO.File]::WriteAllText((Join-Path $fixture '.gitignore'), "ignored/`n")
    [System.IO.File]::WriteAllText((Join-Path $fixture 'valid.cs'), 'class Valid { }')
    [System.IO.Directory]::CreateDirectory((Join-Path $fixture 'ignored')) | Out-Null
    [System.IO.File]::WriteAllBytes((Join-Path $fixture 'ignored\generated.cs'), [byte[]]@())
    [System.IO.File]::WriteAllBytes((Join-Path $fixture 'empty file.txt'), [byte[]]@())
    [System.IO.File]::WriteAllText((Join-Path $fixture 'whitespace file.cs'), " `t`n")
    git -C $fixture add -- '.gitignore' 'valid.cs' 'empty file.txt'
    if ($LASTEXITCODE -ne 0) {
        throw 'Failed to stage the validator test fixture.'
    }

    $failure = $null
    try {
        & $validator -RepositoryRoot $fixture
    }
    catch {
        $failure = $_.Exception.Message
    }

    if (-not $failure -or -not $failure.Contains('empty file.txt') -or -not $failure.Contains('whitespace file.cs') -or $failure.Contains('generated.cs')) {
        throw "Validator did not report the expected files: $failure"
    }

    [System.IO.File]::Delete((Join-Path $fixture 'empty file.txt'))
    [System.IO.File]::Delete((Join-Path $fixture 'whitespace file.cs'))
    & $validator -RepositoryRoot $fixture
    Write-Host 'Empty-file validation tests passed.'
}
finally {
    foreach ($file in [System.IO.Directory]::EnumerateFiles($fixture, '*', [System.IO.SearchOption]::AllDirectories)) {
        [System.IO.File]::SetAttributes($file, [System.IO.FileAttributes]::Normal)
    }

    [System.IO.Directory]::Delete($fixture, $true)
}
