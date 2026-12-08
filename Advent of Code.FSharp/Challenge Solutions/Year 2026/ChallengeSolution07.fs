// Task: https://adventofcode.com/2026/day/7

namespace Advent_of_Code.FSharp.Challenge_Solutions.Year_2026

open System
open Advent_of_Code.FSharp.Utilities
open Advent_of_Code.Shared
open Advent_of_Code.Shared.Utilities

module ChallengeSolution07 =
    type LocationName = LocationName of string

    type Location =
        | Coordinates of (Row * Col)
        | DifferenceFrom of LocationName * (Row * Col)
        | HalfwayBetween of LocationName * LocationName
        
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
                    let locationNames =
                        locationsString
                        |> String.splitByString " and "
                        |> Array.map LocationName
                    
                    HalfwayBetween (locationNames[0], locationNames[1])
                | differenceString ->
                    let differenceParts = differenceString |> String.splitByString " from "
                    let coords = differenceParts[0] |> parseCoordinates
                    let locationFrom = differenceParts[1] |> LocationName

                    DifferenceFrom (locationFrom, coords)

            locationName, location

        let parseInput input =
            input
            |> List.map parseLine
            |> Map.ofList

    type Solution(getInput: unit -> string list, writeLine: string -> unit) =
        
        let getHalfwayPoint (row1: Row, col1: Col) (row2: Row, col2: Col) =
            (row1 + row2) / 2, (col1 + col2) / 2

        let findCoordinates (locationsMap: Map<LocationName, Location>) (startLocation: LocationName) =
            let rec search location =
                match locationsMap[location] with
                | Coordinates coords -> coords
                | HalfwayBetween (loc1, loc2) ->
                    let coords1 = search loc1
                    let coords2 = search loc2
                    getHalfwayPoint coords1 coords2
                | DifferenceFrom (loc, (rowDiff, colDiff)) ->
                    let (row, col) = search loc
                    row + rowDiff, col + colDiff

            search startLocation

        member _.SolveFirstPart() =
            let startLocation = LocationName "SHOVEL"
            let locationsMap =
                getInput()
                |> InputParsing.parseInput

            let (Row row, Col col) = findCoordinates locationsMap startLocation

            writeLine $"Result: {row},{col}"

        member _.SolveSecondPart() : unit =
            writeLine $"Result: {0}"

    type ChallengeSolution07(console: IConsole, reader: ISolutionReader<ChallengeSolution07>) =
        inherit ChallengeSolution<ChallengeSolution07>(console, reader)

        let solution = Solution(reader.ReadLines >> List.ofArray, console.WriteLine)

        override this.SolveFirstPart() = solution.SolveFirstPart()
        override this.SolveSecondPart() = solution.SolveSecondPart()
