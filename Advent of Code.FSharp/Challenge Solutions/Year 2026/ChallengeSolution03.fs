// Task: https://adventofcode.com/2026/day/3

namespace Advent_of_Code.FSharp.Challenge_Solutions.Year_2026

open System
open Advent_of_Code.FSharp.Utilities
open Advent_of_Code.Shared
open Advent_of_Code.Shared.Utilities

module ChallengeSolution03 =

    type Row = 
        | Row of int
        static member (-) (Row a, Row b) = Row (a - b)
        static member (+) (Row a, scalar: int) = Row (a + scalar)
        member this.Value = this |> fun (Row value) -> value

    type Col = 
        | Col of int
        static member (-) (Col a, Col b) = Col (a - b)
        static member (+) (Col a, scalar: int) = Col (a + scalar)
        member this.Value = this |> fun (Col value) -> value

    let getColIfTree (col: Col, char: char) =
        match char with 
        | '#' -> Some col
        | _ -> None

    let getTreesForRow =
        Seq.mapi (fun col char -> Col col, char)
        >> Seq.choose (getColIfTree)
        >> List.ofSeq

    let groupTreesByRow =
        List.mapi (fun row trees ->
            Row row,
            trees |> getTreesForRow
        )

    let getTrees =
        List.mapi (fun row trees ->
            trees
            |> getTreesForRow
            |> List.map (fun col -> Row row, col)
        )
        >> List.collect id

    let getOppositeCorner (row, col) (rowDisplacement, colDisplacement) =
        row + rowDisplacement, col + colDisplacement

    let doOppositeCornersExist (trees) tree1 tree2 displacement =
        trees |> Set.contains (getOppositeCorner tree1 displacement) &&
        trees |> Set.contains (getOppositeCorner tree2 displacement)

    type Solution(getInput: unit -> string list, writeLine: string -> unit) =
        member _.SolveFirstPart() =
            let rows =
                getInput()
                |> groupTreesByRow
                |> List.map (fun (row, cols) -> row, Set.ofList cols)

            let squares =
                rows
                |> List.sumBy (fun (topRow, topCols) ->
                    rows
                    |> List.filter (fst >> (fun bottomRow -> bottomRow > topRow))
                    |> List.sumBy (fun (bottomRow, bottomCols) ->
                        let sideLength = (bottomRow - topRow).Value
                        let commonCols = Set.intersect topCols bottomCols

                        commonCols
                        |> Seq.countWhere (fun leftCol -> (Set.contains (leftCol + sideLength) commonCols))
                    )
                )

            writeLine $"Result: {squares}"

        member _.SolveSecondPart() : unit =
            let treeSet = 
                getInput() 
                |> getTrees
                |> Set.ofList

            let squares : int =
                treeSet
                |> Seq.asPermutations
                |> Seq.sumBy (fun ((row1, col1), (row2, col2)) ->
                    let rowDisplacement = row2.Value - row1.Value
                    let colDisplacement = col2.Value - col1.Value

                    countIf (doOppositeCornersExist treeSet (row1, col1) (row2, col2) (-colDisplacement, rowDisplacement))
                    + countIf (doOppositeCornersExist treeSet (row1, col1) (row2, col2) (colDisplacement, -rowDisplacement))
                )

            let squares = squares / 8

            writeLine $"Result: {squares}"

    type ChallengeSolution03(console: IConsole, reader: ISolutionReader<ChallengeSolution03>) =
        inherit ChallengeSolution<ChallengeSolution03>(console, reader)

        let solution = Solution(reader.ReadLines >> List.ofArray, console.WriteLine)

        override this.SolveFirstPart() = solution.SolveFirstPart()
        override this.SolveSecondPart() = solution.SolveSecondPart()
