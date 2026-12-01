[CmdletBinding(SupportsShouldProcess = $true)]
param (
    [Parameter(Mandatory, Position = 0)]
    [ValidateRange(2015, 9999)]
    [int]$Year,

    [Parameter(Mandatory, Position = 1)]
    [ValidateRange(1, 25)]
    [int]$Day,

    [Parameter(Position = 2)]
    [ValidateSet('CSharp', 'FSharp', 'Both', 'C#', 'F#')]
    [string]$Language = 'Both',

    [string]$RepositoryPath = (Split-Path -Parent $PSScriptRoot)
)

$ErrorActionPreference = 'Stop'

. (Join-Path $PSScriptRoot 'Generator/Templates.ps1')
. (Join-Path $PSScriptRoot 'Generator/Files.ps1')
. (Join-Path $PSScriptRoot 'Generator/CSharp.ps1')
. (Join-Path $PSScriptRoot 'Generator/FSharp.Project.ps1')
. (Join-Path $PSScriptRoot 'Generator/FSharp.ps1')
. (Join-Path $PSScriptRoot 'Generator/Input.ps1')

$context = [PSCustomObject]@{
    Year              = $Year
    Day               = $Day
    DayPadded         = $Day.ToString('D2')
    RepositoryPath    = (Resolve-Path -LiteralPath $RepositoryPath).ProviderPath
    TemplateDirectory = Join-Path $PSScriptRoot 'Templates'
}

$plans = @(
    if ($Language -in 'CSharp', 'C#', 'Both') {
        New-CSharpGenerationPlan -Context $context
    }

    if ($Language -in 'FSharp', 'F#', 'Both') {
        New-FSharpGenerationPlan -Context $context
    }
)

$inputFile = New-InputFilePlan -Context $context

if ($PSCmdlet.ShouldProcess($context.RepositoryPath, "Generate AoC $Year day $Day ($Language)")) {
    foreach ($plan in $plans) {
        foreach ($file in $plan.SourceFiles) {
            Write-NewFile -FilePlan $file
        }
    }

    Write-NewFile -FilePlan $inputFile

    foreach ($plan in $plans) {
        foreach ($update in $plan.ProjectUpdates) {
            Write-ProjectFileUpdate -Update $update
        }
    }
}
