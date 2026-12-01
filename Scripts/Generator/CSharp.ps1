function New-CSharpGenerationPlan {
    param ($Context)

    $sourceFiles = @(
        New-SourceFilePlan -ProjectDirectory 'Advent of Code' -FilePrefix 'ChallengeSolution' -Extension 'cs' -Context $Context
        New-SourceFilePlan -ProjectDirectory 'Advent of Code.Tests' -FilePrefix 'ChallengeSolutionTests' -Extension 'cs' -Context $Context
    )

    [PSCustomObject]@{
        SourceFiles    = $sourceFiles
        ProjectUpdates = @()
    }
}
