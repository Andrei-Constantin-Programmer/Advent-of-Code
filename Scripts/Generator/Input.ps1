function New-InputFilePlan {
    param ($Context)

    $relativePath = "resources/input/$($Context.Year)/$($Context.DayPadded).txt"
    $filePath = Join-Path $Context.RepositoryPath $relativePath
    $exists = Test-Path -LiteralPath $filePath -PathType Leaf

    if (-not $exists -and (Test-Path -LiteralPath $filePath)) {
        throw "Expected a file, but another item exists at: $filePath"
    }

    [PSCustomObject]@{
        FilePath = $filePath
        Exists   = $exists
        Content  = ''
    }
}
