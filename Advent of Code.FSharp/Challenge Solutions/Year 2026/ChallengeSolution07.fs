// Task: https://adventofcode.com/2026/day/7

namespace Advent_of_Code.FSharp.Challenge_Solutions.Year_2026

open System
open Advent_of_Code.FSharp.Utilities
open Advent_of_Code.Shared
open Advent_of_Code.Shared.Utilities
open System.Collections.Generic

module ChallengeSolution07 =
    type LocationName = LocationName of string

    type Location =
        | Coordinates of (Row * Col)
        | DifferenceFrom of LocationName * (Row * Col)
        | HalfwayBetween of LocationName * LocationName

    type LocationsMap = Map<LocationName, Location>

    type Equation =
        {
            Coefficients: (LocationName * float) list
            Value: float * float
        }

    module InputParsing =

        let private parseCoordinates coordsString =
            let coords =
                coordsString
                |> String.split ','
                |> Array.map String.parseInt

            Row coords[0], Col coords[1]

        let parseLine line =
            let inputParts = line |> String.splitByString " is "
            let locationName = LocationName inputParts[0]
            let location =
                match inputParts[1] with
                | StartsWith "at " coordsString ->
                    coordsString 
                    |> parseCoordinates
                    |> Coordinates
                | StartsWith "between " locationsString ->
                    let referenceLocationNames =
                        locationsString
                        |> String.splitByString " and "
                        |> Array.map LocationName
                    
                    HalfwayBetween (referenceLocationNames[0], referenceLocationNames[1])
                | differenceString ->
                    let differenceParts = differenceString |> String.splitByString " from "
                    let coords = differenceParts[0] |> parseCoordinates
                    let referenceLocation = differenceParts[1] |> LocationName

                    DifferenceFrom (referenceLocation, coords)

            locationName, location

        let parseInputAsList input =
            input 
            |> List.map parseLine

        let parseInputAsMap =
            parseInputAsList
            >> Map.ofList

    type Solution(getInput: unit -> string list, writeLine: string -> unit) =
        
        let getHalfwayPoint (row1: Row, col1: Col) (row2: Row, col2: Col) =
            (row1 + row2) / 2, (col1 + col2) / 2

        let findCoordinates (locationsMap: LocationsMap) (locationToFind: LocationName) =
            let rec search location =
                match locationsMap[location] with
                | Coordinates coords -> coords
                | HalfwayBetween (loc1, loc2) ->
                    let refCoords1 = search loc1
                    let refCoords2 = search loc2
                    getHalfwayPoint refCoords1 refCoords2
                | DifferenceFrom (loc, (rowDiff, colDiff)) ->
                    let (row, col) = search loc
                    row + rowDiff, col + colDiff

            search locationToFind

        let toEquation (locationName, location) =
            match location with
            | Coordinates (Row row, Col col) -> // a = row, col
                {
                    Coefficients = (locationName, 1.0) |> List.singleton
                    Value = float row, float col
                }
            | DifferenceFrom (referenceLocation, (Row rowDiff, Col colDiff)) -> // a - b = rowDiff, colDiff
                {
                    Coefficients =
                        [
                            locationName, 1.0
                            referenceLocation, -1.0
                        ]
                    Value = float rowDiff, float colDiff
                }
            | HalfwayBetween (referenceLocation1, referenceLocation2) -> // 2a - b - c = 0, 0
                {
                    Coefficients =
                        [
                            locationName, 2.0
                            referenceLocation1, -1.0
                            referenceLocation2, -1.0
                        ]
                    Value = 0.0, 0.0
                }

        let getLocationNames (equations: Equation list) =
            equations
            |> List.collect _.Coefficients
            |> List.map fst
            |> List.distinct
            |> List.sort

        let getCoefficients (locationNames: LocationName list) (equation: Equation) =
            let getCoefficient locationName =
                equation.Coefficients
                |> List.filter (fun (name, _) -> name = locationName)
                |> List.sumBy (fun (_, value) -> value)

            locationNames
            |> List.map getCoefficient

        let createAugmentedMatrix (locationNames: LocationName list) (equations: Equation list) =
            (*
                   | A  | B  | C  | ... ||  Row   |  Col   |
               --------------------------------------------|
               Eq1 | a1 | b1 | c1 | ... ||  row1  |  col1  |
               Eq2 | a2 | b2 | c2 | ... ||  row2  |  col2  |
               Eq3 | a3 | b3 | c3 | ... ||  row3  |  col3  |
               ... | .. | .. | .. | ... ||  ....  |  ....  |
            *)
            equations
            |> List.map (fun equation ->
                let coefficients = getCoefficients locationNames equation
                let (rowValue, colValue) = equation.Value
                
                coefficients @ [rowValue; colValue]
            )

        let solveMatrix (augmentedMatrix: float list list) = 
            let matrix = augmentedMatrix |> array2D

            let rowCount = Array2D.length1 matrix
            let colCount = Array2D.length2 matrix
            let variableCount = colCount - 2

            let findPivot startRow col =
                seq { startRow .. rowCount - 1 }
                |> Seq.maxBy (fun row -> matrix[row, col] |> abs)

            let movePivot row pivotIndex =
                for j in 0 .. colCount - 1 do
                    swap &matrix[row, j] &matrix[pivotIndex, j]
                
            let normalisePivotRow row col =
                let pivot = matrix[row, col]

                matrix[row, col] <- 0.0

                for j in col + 1 .. colCount - 1 do
                    matrix[row, j] <- matrix[row, j] / pivot

            let eliminateCoefficient pivotRow col row =
                let factor = matrix[row, col]
                    
                if factor <> 0.0 then
                    matrix[row, col] <- 0.0

                    for j in col + 1 .. colCount - 1 do
                        matrix[row, j] <- matrix[row, j] - factor * matrix[pivotRow, j]

            let mutable pivotRow = 0
            let pivots = Dictionary<int, int>()

            for col in 0 .. variableCount - 1 do
                if pivotRow < rowCount then
                    let pivotIndex = findPivot pivotRow col

                    if matrix[pivotIndex, col] <> 0 then
                        if pivotIndex <> pivotRow then
                            do movePivot pivotRow pivotIndex

                        do normalisePivotRow pivotRow col

                        [0 .. rowCount - 1]
                        |> List.filter ((<>) pivotRow)
                        |> List.iter (eliminateCoefficient pivotRow col)

                        pivots[col] <- pivotRow
                        pivotRow <- pivotRow + 1

            matrix, pivots

        let findLocationInSolvedMatrix 
            (locationNames: LocationName list)
            (solvedMatrix: float array2d)
            (pivots: Dictionary<int, int>)
            (locationToFind: LocationName) =
            locationNames
            |> List.findIndex ((=) locationToFind)
            |> fun index ->
                let pivotRow = pivots[index]

                let row = solvedMatrix[pivotRow, locationNames.Length]
                let col = solvedMatrix[pivotRow, locationNames.Length + 1]

                Float.toIntRounded row, Float.toIntRounded col

        member _.SolveFirstPart() =
            let locationToFind = LocationName "SHOVEL"
            let locationsMap =
                getInput()
                |> InputParsing.parseInputAsMap

            let (Row row, Col col) = findCoordinates locationsMap locationToFind

            writeLine $"Result: {row},{col}"

        member _.SolveSecondPart() : unit =
            let locationToFind = LocationName "X"
            let locations =
                getInput()
                |> InputParsing.parseInputAsList

            let equations = locations |> List.map toEquation
            let locationNames = equations |> getLocationNames

            let augmentedMatrix = createAugmentedMatrix locationNames equations
            let solvedMatrix, pivots = solveMatrix augmentedMatrix
            
            let row, col = findLocationInSolvedMatrix locationNames solvedMatrix pivots locationToFind

            writeLine $"Result: {row},{col}"

    type ChallengeSolution07(console: IConsole, reader: ISolutionReader<ChallengeSolution07>) =
        inherit ChallengeSolution<ChallengeSolution07>(console, reader)

        let solution = Solution(reader.ReadLines >> List.ofArray, console.WriteLine)

        override this.SolveFirstPart() = solution.SolveFirstPart()
        override this.SolveSecondPart() = solution.SolveSecondPart()
