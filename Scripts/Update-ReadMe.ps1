param (
    [string]$RepositoryPath = (Split-Path -Parent $PSScriptRoot)
)

$ErrorActionPreference = 'Stop'

function Update-Readme {
    $readmePath = Join-Path $RepositoryPath 'README.md'

    $languages = @(
        @{
            Name = 'C#'
            Extension = '.cs'
            Directory = 'Advent of Code'
        },
        @{
            Name = 'F#'
            Extension = '.fs'
            Directory = 'Advent of Code.FSharp'
        }
    )

    $solutions = foreach ($language in $languages) {
        $solutionPath = Join-Path $RepositoryPath `
            "$($language.Directory)\Challenge Solutions"

        if (-not (Test-Path -LiteralPath $solutionPath)) {
            continue
        }

        $yearFolders = Get-ChildItem -LiteralPath $solutionPath -Directory |
            Where-Object { $_.Name -match '^Year \d{4}$' }

        foreach ($folder in $yearFolders) {
            $year = $folder.Name -replace 'Year ', ''

            $hasSolutions = Get-ChildItem `
                -LiteralPath $folder.FullName -Recurse -File |
                Where-Object { $_.Extension -eq $language.Extension } |
                Select-Object -First 1

            if (-not $hasSolutions) {
                continue
            }

            $relativePath = (
                "$($language.Directory)/Challenge Solutions/$($folder.Name)"
            ) -replace ' ', '%20'

            [PSCustomObject]@{
                Year = $year
                Link = "[Solutions $($language.Name)]($relativePath)"
            }
        }
    }

    $table = @(
        '| Year | Link to challenges | Link to my solutions |'
        '| ---- | ------------------ | -------------------- |'
    )

    $table += $solutions |
        Group-Object Year |
        Sort-Object Name |
        ForEach-Object {
            $year = $_.Name
            $challengeLink = "[Advent of Code $year](https://adventofcode.com/$year)"
            $solutionLinks = $_.Group.Link -join ' \| '

            "| $year | $challengeLink | $solutionLinks |"
        }

    $content = [System.IO.File]::ReadAllText($readmePath)
    $lineEnding = if ($content.Contains("`r`n")) { "`r`n" } else { "`n" }

    $pattern = '(?s)(?<=<!-- BEGIN SOLUTIONS TABLE -->).*?(?=<!-- END SOLUTIONS TABLE -->)'

    if ([regex]::Matches($content, $pattern).Count -ne 1) {
        throw 'Expected exactly one solutions table section in README.md.'
    }

    $replacement = $lineEnding + ($table -join $lineEnding) + $lineEnding
    $updatedContent = [regex]::Replace($content, $pattern, $replacement)

    if ($updatedContent -ne $content) {
        [System.IO.File]::WriteAllText(
            $readmePath,
            $updatedContent,
            [System.Text.UTF8Encoding]::new($false)
        )

        Write-Host 'README.md has been updated.'
    }
    else {
        Write-Host 'README.md is already up to date.'
    }
}

$mutex = $null
$lockAcquired = $false

try {
    $mutex = [System.Threading.Mutex]::new(
        $false,
        'AdventOfCode-UpdateReadme'
    )

    try {
        $lockAcquired = $mutex.WaitOne()
    }
    catch [System.Threading.AbandonedMutexException] {
        $lockAcquired = $true
    }

    Update-Readme
}
finally {
    if ($null -ne $mutex) {
        if ($lockAcquired) {
            $mutex.ReleaseMutex()
        }

        $mutex.Dispose()
    }
}
