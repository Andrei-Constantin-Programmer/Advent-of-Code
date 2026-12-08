namespace Advent_of_Code.FSharp.Challenge_Solutions.Year_2026.Tests

open Advent_of_Code.Tests.Shared
open Xunit
open Advent_of_Code.FSharp.Challenge_Solutions.Year_2026.ChallengeSolution07
open Advent_of_Code.FSharp.Tests.TestUtilities
open TestExtensions

module ChallengeSolutionTests07 =

    let getSampleInput() : string list =
        [
            "A is at 10606,13707"
            "B is +17,-161 from A"
            "C is -91,+60 from D"
            "E is at 10379,13888"
            "G is +0,-0 from H"
            "SHOVEL is between F and C"
            "F is at 9960,13817"
            "D is between E and B"
        ]

    let getRealInput() : string list = TestHelpers.GetInputFileContents(2026, 7) |> List.ofArray

    [<Fact>]
    let ``SolveFirstPart with sample input`` () =
        // Arrange
        let writeLineFake = WriteLineFake()

        let challengeSolution = Solution(getSampleInput, writeLineFake.WriteLine)

        // Act
        challengeSolution.SolveFirstPart()

        // Assert
        writeLineFake.VerifyCalledContaining "10185,13797" 1

    [<Fact>]
    let ``SolveFirstPart with real input``() =
        // Arrange
        let writeLineFake = WriteLineFake()

        let challengeSolution = Solution(getRealInput, writeLineFake.WriteLine)

        // Act
        challengeSolution.SolveFirstPart()

        // Assert
        writeLineFake.VerifyCalledContaining "10353,11370" 1

    [<Fact(Skip = TestHelpers.NotYetFinished)>]
    let ``SolveSecondPart with sample input`` () =
        // Arrange
        let writeLineFake = WriteLineFake()

        let challengeSolution = Solution(getSampleInput, writeLineFake.WriteLine)

        // Act
        challengeSolution.SolveSecondPart()

        // Assert
        writeLineFake.VerifyCalledContaining "" 1

    [<Fact(Skip = TestHelpers.NotYetFinished)>]
    let ``SolveSecondPart with real input``() =
        // Arrange
        let writeLineFake = WriteLineFake()

        let challengeSolution = Solution(getRealInput, writeLineFake.WriteLine)

        // Act
        challengeSolution.SolveSecondPart()

        // Assert
        writeLineFake.VerifyCalledContaining "" 1
