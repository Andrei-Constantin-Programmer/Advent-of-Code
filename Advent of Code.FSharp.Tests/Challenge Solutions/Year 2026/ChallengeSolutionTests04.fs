namespace Advent_of_Code.FSharp.Challenge_Solutions.Year_2026.Tests

open Advent_of_Code.Tests.Shared
open Xunit
open Advent_of_Code.FSharp.Challenge_Solutions.Year_2026.ChallengeSolution04
open Advent_of_Code.FSharp.Tests.TestUtilities
open TestExtensions

module ChallengeSolutionTests04 =

    let getSampleInput1() : string list =
        [
            "rgbrgbrgbr"
            "?rv"
            "o??v???y"
            "??bg?v??"
            "??b?????"
            "???"
        ]

    let getSampleInput2() : string list =
        [
            "rro??"
            "?g"
            "?g???"
            "??r?????"
            "??g?"
            "??"
            "yy?v?o"
            "???v"
            "b?g??"
            "?y??v?or"
            "????r?o"
            "??"
            "?????"
            "?r??v?r"
        ]

    let getRealInput() : string list = TestHelpers.GetInputFileContents(2026, 4) |> List.ofArray

    [<Fact>]
    let ``SolveFirstPart with sample input`` () =
        // Arrange
        let writeLineFake = WriteLineFake()

        let challengeSolution = Solution(getSampleInput1, writeLineFake.WriteLine)

        // Act
        challengeSolution.SolveFirstPart()

        // Assert
        writeLineFake.VerifyCalledContainingInt 16 1

    [<Fact>]
    let ``SolveFirstPart with real input``() =
        // Arrange
        let writeLineFake = WriteLineFake()

        let challengeSolution = Solution(getRealInput, writeLineFake.WriteLine)

        // Act
        challengeSolution.SolveFirstPart()

        // Assert
        writeLineFake.VerifyCalledContainingInt 7973 1

    [<Fact>]
    let ``SolveSecondPart with sample input`` () =
        // Arrange
        let writeLineFake = WriteLineFake()

        let challengeSolution = Solution(getSampleInput2, writeLineFake.WriteLine)

        // Act
        challengeSolution.SolveSecondPart()

        // Assert
        writeLineFake.VerifyCalledContainingInt 16 1

    [<Fact>]
    let ``SolveSecondPart with real input``() =
        // Arrange
        let writeLineFake = WriteLineFake()

        let challengeSolution = Solution(getRealInput, writeLineFake.WriteLine)

        // Act
        challengeSolution.SolveSecondPart()

        // Assert
        writeLineFake.VerifyCalledContainingInt 1919 1
