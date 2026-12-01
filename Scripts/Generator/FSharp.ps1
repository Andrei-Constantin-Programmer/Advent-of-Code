function New-FSharpGenerationPlan {
    param ($Context)

    $sourceFiles = @(
        New-SourceFilePlan -ProjectDirectory 'Advent of Code.FSharp' -FilePrefix 'ChallengeSolution' -Extension 'fs' -Context $Context
        New-SourceFilePlan -ProjectDirectory 'Advent of Code.FSharp.Tests' -FilePrefix 'ChallengeSolutionTests' -Extension 'fs' -Context $Context
    )

    $projectUpdates = @(
        foreach ($file in $sourceFiles) {
            Get-FSharpProjectUpdate -FilePlan $file -Context $Context
        }
    )

    [PSCustomObject]@{
        SourceFiles    = $sourceFiles
        ProjectUpdates = $projectUpdates
    }
}
