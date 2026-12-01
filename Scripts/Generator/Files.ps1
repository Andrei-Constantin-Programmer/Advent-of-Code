function New-SourceFilePlan {
    param (
        [string]$ProjectDirectory,
        [string]$FilePrefix,
        [string]$Extension,
        $Context
    )

    $projectPath = Join-Path $Context.RepositoryPath $ProjectDirectory
    if (-not (Test-Path -LiteralPath $projectPath -PathType Container)) {
        throw "Project directory not found: $projectPath"
    }

    $yearDirectory = "Year $($Context.Year)"
    $fileName = "$FilePrefix$($Context.DayPadded).$Extension"
    $relativePath = "Challenge Solutions\$yearDirectory\$fileName"
    $filePath = Join-Path (Join-Path (Join-Path $projectPath 'Challenge Solutions') $yearDirectory) $fileName
    $exists = Test-Path -LiteralPath $filePath -PathType Leaf

    if (-not $exists -and (Test-Path -LiteralPath $filePath)) {
        throw "Expected a file, but another item exists at: $filePath"
    }

    $content = if (-not $exists) {
        Expand-Template -TemplateName "$FilePrefix.$Extension.template" -Context $Context
    }

    [PSCustomObject]@{
        ProjectPath  = $projectPath
        RelativePath = $relativePath
        FilePath     = $filePath
        FilePrefix   = $FilePrefix
        Extension    = $Extension
        Exists       = $exists
        Content      = $content
    }
}

function Write-NewFile {
    param ($FilePlan)

    if ($FilePlan.Exists) {
        Write-Host "Skipped (exists): $($FilePlan.FilePath)"
        return
    }

    $directory = Split-Path -Parent $FilePlan.FilePath
    [void][System.IO.Directory]::CreateDirectory($directory)

    $stream = [System.IO.File]::Open($FilePlan.FilePath, [System.IO.FileMode]::CreateNew)
    try {
        $bytes = [System.Text.UTF8Encoding]::new($false).GetBytes([string]$FilePlan.Content)
        $stream.Write($bytes, 0, $bytes.Length)
    }
    finally {
        $stream.Dispose()
    }

    Write-Host "Created: $($FilePlan.FilePath)"
}

function Write-ProjectFileUpdate {
    param ($Update)

    if ([System.IO.File]::ReadAllText($Update.Path) -cne $Update.OriginalContent) {
        throw "Project file changed during generation; rerun the script: $($Update.Path)"
    }

    $utf8 = [System.Text.UTF8Encoding]::new($false)
    [System.IO.File]::WriteAllText($Update.Path, $Update.Content, $utf8)
    Write-Host "Registered $($Update.Include) in $(Split-Path -Leaf $Update.Path)"
}
