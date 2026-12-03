namespace Advent_of_Code.FSharp.Challenge_Solutions.Year_2026.Tests

open Advent_of_Code.Tests.Shared
open Xunit
open Advent_of_Code.FSharp.Challenge_Solutions.Year_2026.ChallengeSolution03
open Advent_of_Code.FSharp.Tests.TestUtilities
open TestExtensions

module ChallengeSolutionTests03 =

    let getSampleInput() : string list =
        [
            ""
        ]

    let getRealInput() : string list = TestHelpers.GetInputFileContents(2026, 3) |> List.ofArray

    [<Fact(Skip = TestHelpers.NotYetFinished)>]
    let ``SolveFirstPart with sample input`` () =
        // Arrange
        let writeLineFake = WriteLineFake()

        let challengeSolution = Solution(getSampleInput, writeLineFake.WriteLine)

        // Act
        challengeSolution.SolveFirstPart()

        // Assert
        writeLineFake.VerifyCalledContainingInt (-1) 1

    [<Fact(Skip = TestHelpers.NotYetFinished)>]
    let ``SolveFirstPart with real input``() =
        // Arrange
        let writeLineFake = WriteLineFake()

        let challengeSolution = Solution(getRealInput, writeLineFake.WriteLine)

        // Act
        challengeSolution.SolveFirstPart()

        // Assert
        writeLineFake.VerifyCalledContainingInt (-1) 1

    [<Fact(Skip = TestHelpers.NotYetFinished)>]
    let ``SolveSecondPart with sample input`` () =
        // Arrange
        let writeLineFake = WriteLineFake()

        let challengeSolution = Solution(getSampleInput, writeLineFake.WriteLine)

        // Act
        challengeSolution.SolveSecondPart()

        // Assert
        writeLineFake.VerifyCalledContainingInt (-1) 1

    [<Fact(Skip = TestHelpers.NotYetFinished)>]
    let ``SolveSecondPart with real input``() =
        // Arrange
        let writeLineFake = WriteLineFake()

        let challengeSolution = Solution(getRealInput, writeLineFake.WriteLine)

        // Act
        challengeSolution.SolveSecondPart()

        // Assert
        writeLineFake.VerifyCalledContainingInt (-1) 1
