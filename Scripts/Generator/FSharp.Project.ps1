function Get-FSharpProjectUpdate {
    param ($FilePlan, $Context)

    $projectPath = Get-FSharpProjectPath $FilePlan.ProjectPath
    $original = [System.IO.File]::ReadAllText($projectPath)

    $xml = [System.Xml.XmlDocument]::new()
    $xml.PreserveWhitespace = $true
    $xml.Load($projectPath)

    $compileItems = @(Get-CompileItems $xml)

    if (Test-CompileItemExists $compileItems $FilePlan.RelativePath) {
        return
    }

    $anchors = @(Get-ChallengeAnchors $compileItems $FilePlan.FilePrefix)
    $insertionPoint = Get-InsertionPoint $anchors $Context $projectPath

    $include = Add-CompileItem $xml $insertionPoint $FilePlan.RelativePath
    $updated = Format-ProjectXml $xml $original

    [PSCustomObject]@{
        Path            = $projectPath
        OriginalContent = $original
        Content         = $updated
        Include         = $include
    }
}

function Get-FSharpProjectPath {
    param ([string]$ProjectDirectory)

    $projects = @(Get-ChildItem `
        -LiteralPath $ProjectDirectory `
        -Filter '*.fsproj' `
        -File)

    if ($projects.Count -ne 1) {
        throw "Expected exactly one .fsproj in $ProjectDirectory."
    }

    return $projects[0].FullName
}

function Get-CompileItems {
    param ([System.Xml.XmlDocument]$Xml)

    $xpath = "/*[local-name()='Project']" +
             "/*[local-name()='ItemGroup']" +
             "/*[local-name()='Compile'][@Include]"

    return $Xml.SelectNodes($xpath)
}

function Get-CompileItems {
    param ([System.Xml.XmlDocument]$Xml)

    $xpath = "/*[local-name()='Project']" +
             "/*[local-name()='ItemGroup']" +
             "/*[local-name()='Compile'][@Include]"

    return $Xml.SelectNodes($xpath)
}

function Test-CompileItemExists {
    param ($CompileItems, [string]$Include)

    $normalisedInclude = $Include.Replace('/', '\')

    foreach ($item in $CompileItems) {
        $existingInclude = $item.GetAttribute('Include').Replace('/', '\')

        if ($existingInclude -eq $normalisedInclude) {
            return $true
        }
    }

    return $false
}

function Get-ChallengeAnchors {
    param ($CompileItems, [string]$FilePrefix)

    $prefix = [regex]::Escape($FilePrefix)
    $pattern = "^Challenge Solutions\\Year (?<year>\d{4})\\$prefix(?<day>\d{2})\.fs$"

    foreach ($item in $CompileItems) {
        $include = $item.GetAttribute('Include').Replace('/', '\')

        if ($include -match '[*?]') {
            throw "Wildcard Compile entries are not supported: $include"
        }

        $parsed = [regex]::Match(
            $include,
            $pattern,
            [System.Text.RegularExpressions.RegexOptions]::IgnoreCase
        )

        if ($parsed.Success) {
            [PSCustomObject]@{
                Node = $item
                Key  = ([int]$parsed.Groups['year'].Value * 100) +
                        [int]$parsed.Groups['day'].Value
            }
        }
    }
}

function Get-InsertionPoint {
    param ($Anchors, $Context, [string]$ProjectPath)

    if ($Anchors.Count -eq 0) {
        throw "No existing challenge Compile entry found in $ProjectPath."
    }

    $targetKey = ($Context.Year * 100) + $Context.Day

    $next = $Anchors |
        Where-Object { $_.Key -gt $targetKey } |
        Select-Object -First 1

    $insertBefore = $null -ne $next

    $anchor = if ($insertBefore) {
        $next.Node
    }
    else {
        $Anchors[-1].Node
    }

    if ($anchor.HasAttribute('Condition') -or
        $anchor.ParentNode.HasAttribute('Condition')) {
        throw "Cannot infer a safe insertion point from a conditional Compile entry in $ProjectPath."
    }

    [PSCustomObject]@{
        Anchor       = $anchor
        InsertBefore = $insertBefore
    }
}

function Add-CompileItem {
    param (
        [System.Xml.XmlDocument]$Xml,
        $InsertionPoint,
        [string]$Include
    )

    $anchor = $InsertionPoint.Anchor
    $parent = $anchor.ParentNode

    $newItem = $Xml.CreateElement(
        $anchor.Prefix,
        'Compile',
        $anchor.NamespaceURI
    )

    if ($anchor.GetAttribute('Include').Contains('/')) {
        $Include = $Include.Replace('\', '/')
    }

    $newItem.SetAttribute('Include', $Include)

    $indent = $anchor.PreviousSibling
    $hasIndent = $null -ne $indent -and
        $indent.NodeType -eq [System.Xml.XmlNodeType]::Whitespace

    if ($InsertionPoint.InsertBefore) {
        [void]$parent.InsertBefore($newItem, $anchor)

        if ($hasIndent) {
            [void]$parent.InsertBefore($indent.CloneNode($true), $anchor)
        }
    }
    else {
        if ($hasIndent) {
            $separator = $indent.CloneNode($true)

            [void]$parent.InsertAfter($separator, $anchor)
            [void]$parent.InsertAfter($newItem, $separator)
        }
        else {
            [void]$parent.InsertAfter($newItem, $anchor)
        }
    }

    return $Include
}

function Format-ProjectXml {
    param (
        [System.Xml.XmlDocument]$Xml,
        [string]$OriginalContent
    )

    $lineEnding = if ($OriginalContent.Contains("`r`n")) {
        "`r`n"
    }
    else {
        "`n"
    }

    if ($Xml.FirstChild -is [System.Xml.XmlDeclaration] -and
        $Xml.FirstChild.Encoding) {
        $Xml.FirstChild.Encoding = 'utf-8'
    }

    return $Xml.OuterXml -replace '\r\n|\n|\r', $lineEnding
}
