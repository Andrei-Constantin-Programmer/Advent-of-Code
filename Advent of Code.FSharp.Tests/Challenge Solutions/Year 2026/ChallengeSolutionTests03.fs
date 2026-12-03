namespace Advent_of_Code.FSharp.Challenge_Solutions.Year_2026.Tests

open Advent_of_Code.Tests.Shared
open Xunit
open Advent_of_Code.FSharp.Challenge_Solutions.Year_2026.ChallengeSolution03
open Advent_of_Code.FSharp.Tests.TestUtilities
open TestExtensions

module ChallengeSolutionTests03 =

    let getSampleInput1() : string list =
        [
            "#.###"
            ".##.#"
            "##.##"
            ".#.#."
            ".##.#"
        ]

    let getSampleInput2() : string list =
        [
            "#...#.."
            "......."
            "..#...#"
            "......."
            "#...#.."
            "......."
            "..#...#"
        ]

    let getSampleInput3() : string list =
        [
            "#.#.#"
            "....."
            "#.#.#"
            "....."
            "#.#.#"
        ]

    let getSampleInput4() : string list =
        [
            "#####"
            "#####"
            "#####"
            "#####"
            "#####"
        ]

    let getSampleInput5() : string list =
        [
            "#...#"
            "....."
            "....."
            "....."
            "#...#"
        ]

    let getSampleInput6() : string list =
        [
            ".#..."
            "....#"
            "....."
            "#...."
            "...#."
        ]

    let getSampleInput7() : string list =
        [
            "#..#..#"
            "......."
            "......."
            "#..#..#"
            "......."
            "......."
            "#..#..#"
        ]

    let getSampleInput8() : string list =
        [
            "#######"
            "#######"
            "#######"
            "#######"
            "#######"
            "#######"
            "#######"
        ]

    let getRealInput() : string list = TestHelpers.GetInputFileContents(2026, 3) |> List.ofArray

    [<Fact>]
    let ``SolveFirstPart with sample input 1`` () =
        // Arrange
        let writeLineFake = WriteLineFake()

        let challengeSolution = Solution(getSampleInput1, writeLineFake.WriteLine)

        // Act
        challengeSolution.SolveFirstPart()

        // Assert
        writeLineFake.VerifyCalledContainingInt 1 1

    [<Fact>]
    let ``SolveFirstPart with sample input 2`` () =
        // Arrange
        let writeLineFake = WriteLineFake()

        let challengeSolution = Solution(getSampleInput2, writeLineFake.WriteLine)

        // Act
        challengeSolution.SolveFirstPart()

        // Assert
        writeLineFake.VerifyCalledContainingInt 2 1

    [<Fact>]
    let ``SolveFirstPart with sample input 3`` () =
        // Arrange
        let writeLineFake = WriteLineFake()

        let challengeSolution = Solution(getSampleInput3, writeLineFake.WriteLine)

        // Act
        challengeSolution.SolveFirstPart()

        // Assert
        writeLineFake.VerifyCalledContainingInt 5 1

    [<Fact>]
    let ``SolveFirstPart with sample input 4`` () =
        // Arrange
        let writeLineFake = WriteLineFake()

        let challengeSolution = Solution(getSampleInput4, writeLineFake.WriteLine)

        // Act
        challengeSolution.SolveFirstPart()

        // Assert
        writeLineFake.VerifyCalledContainingInt 30 1

    [<Fact>]
    let ``SolveFirstPart with real input``() =
        // Arrange
        let writeLineFake = WriteLineFake()

        let challengeSolution = Solution(getRealInput, writeLineFake.WriteLine)

        // Act
        challengeSolution.SolveFirstPart()

        // Assert
        writeLineFake.VerifyCalledContainingInt 415 1

    [<Fact>]
    let ``SolveSecondPart with sample input 5`` () =
        // Arrange
        let writeLineFake = WriteLineFake()

        let challengeSolution = Solution(getSampleInput5, writeLineFake.WriteLine)

        // Act
        challengeSolution.SolveSecondPart()

        // Assert
        writeLineFake.VerifyCalledContainingInt 1 1

    [<Fact>]
    let ``SolveSecondPart with sample input 6`` () =
        // Arrange
        let writeLineFake = WriteLineFake()

        let challengeSolution = Solution(getSampleInput6, writeLineFake.WriteLine)

        // Act
        challengeSolution.SolveSecondPart()

        // Assert
        writeLineFake.VerifyCalledContainingInt 1 1

    [<Fact>]
    let ``SolveSecondPart with sample input 7`` () =
        // Arrange
        let writeLineFake = WriteLineFake()

        let challengeSolution = Solution(getSampleInput7, writeLineFake.WriteLine)

        // Act
        challengeSolution.SolveSecondPart()

        // Assert
        writeLineFake.VerifyCalledContainingInt 6 1

    [<Fact>]
    let ``SolveSecondPart with sample input 8`` () =
        // Arrange
        let writeLineFake = WriteLineFake()

        let challengeSolution = Solution(getSampleInput8, writeLineFake.WriteLine)

        // Act
        challengeSolution.SolveSecondPart()

        // Assert
        writeLineFake.VerifyCalledContainingInt 196 1

    [<Fact>]
    let ``SolveSecondPart with real input``() =
        // Arrange
        let writeLineFake = WriteLineFake()

        let challengeSolution = Solution(getRealInput, writeLineFake.WriteLine)

        // Act
        challengeSolution.SolveSecondPart()

        // Assert
        writeLineFake.VerifyCalledContainingInt 2553 1
