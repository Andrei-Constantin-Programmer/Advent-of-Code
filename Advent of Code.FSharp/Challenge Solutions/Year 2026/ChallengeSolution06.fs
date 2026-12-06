// Task: https://adventofcode.com/2026/day/6

namespace Advent_of_Code.FSharp.Challenge_Solutions.Year_2026

open System
open Advent_of_Code.FSharp.Utilities
open Advent_of_Code.Shared
open Advent_of_Code.Shared.Utilities
open System.Collections.Generic

module ChallengeSolution06 =

    type LightId = LightId of int
    type LightsGrid = Map<LightId, Set<LightId>>

    module LightId =
        let ofString = String.parseInt >> LightId
        let value (LightId value) = value

    type Solution(getInput: unit -> string list, writeLine: string -> unit) =

        let parseInputLine line =
            let inputParts = line |> String.split '-'
            let lightId = inputParts[0] |> LightId.ofString
            let connections =
                inputParts[1]
                |> String.split ','
                |> List.ofArray
                |> List.map LightId.ofString

            lightId, connections
            
        let readLightsGrid() : LightsGrid =
            getInput()
            |> List.map parseInputLine
            |> List.collect (fun (lightId, connections) -> 
                List.allPairsOrdered [lightId] connections)
            |> List.groupBy fst
            |> List.map (fun (lightId, connections) ->
                lightId, connections |> Seq.map snd |> Set)
            |> Map

        let getEdgeLights (lightsGrid: LightsGrid) =
            let isEdge _lightId connections =
                Set.count connections < 4

            lightsGrid
            |> Map.filter isEdge
            |> Map.keys
            |> Set

        let findMiddlePoint (lightsGrid: LightsGrid) =
            let rec bfs visited frontier =
                let visited = Set.union visited frontier

                if frontier.IsEmpty then
                    None
                elif frontier.Count = 1 then
                    frontier |> Seq.exactlyOne |> Some
                else
                    let nextFrontier =
                        frontier
                        |> Seq.collect (fun lightId -> lightsGrid[lightId])
                        |> Set.ofSeq
                        |> Set.difference <| visited

                    bfs visited nextFrontier

            let edgeLights = getEdgeLights lightsGrid
            bfs Set.empty edgeLights

        member _.SolveFirstPart() =
            let lightsGrid = readLightsGrid()
            let middlePoint = 
                lightsGrid 
                |> findMiddlePoint 
                |> Option.failwith $"No middle point found"
                |> LightId.value

            writeLine $"Result: {middlePoint}"

        member _.SolveSecondPart() : unit =
            writeLine $"Result: {0}"

    type ChallengeSolution06(console: IConsole, reader: ISolutionReader<ChallengeSolution06>) =
        inherit ChallengeSolution<ChallengeSolution06>(console, reader)

        let solution = Solution(reader.ReadLines >> List.ofArray, console.WriteLine)

        override this.SolveFirstPart() = solution.SolveFirstPart()
        override this.SolveSecondPart() = solution.SolveSecondPart()
