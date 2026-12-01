param([string]$Compiler = 'g++')
$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path $PSScriptRoot -Parent
Push-Location $projectRoot
try {
    $testRoot = Join-Path $projectRoot 'build/foundation-smoke'
    New-Item -ItemType Directory -Force $testRoot | Out-Null
    $config = Get-Content Makefile
    $flags = ((($config | Where-Object { $_ -match '^CXXFLAGS = ' }) -replace '^CXXFLAGS = ', '').Trim()) -split '\s+'
    $sources = ((($config | Where-Object { $_ -match '^SRCS = ' }) -replace '^SRCS = ', '').Trim()) -split '\s+'
    $objects = @()
    foreach ($source in $sources) {
        $object = Join-Path $testRoot ([System.IO.Path]::GetFileNameWithoutExtension($source) + '.o')
        & $Compiler @flags -c $source -o $object
        if ($LASTEXITCODE -ne 0) { throw "Compilation failed: $source" }
        $objects += $object
    }
    $program = Join-Path $testRoot 'simulator.exe'
    & $Compiler @flags -o $program @objects
    if ($LASTEXITCODE -ne 0) { throw 'Link failed' }
    foreach ($case in @(@('data/input.txt', 10), @('data/sample20.txt', 15))) {
        $output = & $program $case[0]
        if ($LASTEXITCODE -ne 0 -or $output[-1] -notmatch (': ' + $case[1] + '$')) {
            throw "Wrong FIFO result for $($case[0])"
        }
    }
    foreach ($content in @('', '1 2 -3', '1 x', '2147483648')) {
        $fixture = Join-Path $testRoot 'invalid.txt'
        [System.IO.File]::WriteAllText($fixture, $content)
        $process = Start-Process -FilePath $program -ArgumentList @('build/foundation-smoke/invalid.txt') -NoNewWindow -Wait -PassThru -RedirectStandardError (Join-Path $testRoot 'error.txt') -RedirectStandardOutput (Join-Path $testRoot 'output.txt')
        if ($process.ExitCode -ne 1) { throw 'Invalid input was accepted' }
    }
    Write-Output 'PASS: clean compilation, FIFO 10/15 faults, empty/negative/invalid/overflow input'
} finally {
    Pop-Location
}
