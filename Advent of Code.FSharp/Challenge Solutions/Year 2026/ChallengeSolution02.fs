// Task: https://adventofcode.com/2026/day/2

namespace Advent_of_Code.FSharp.Challenge_Solutions.Year_2026

open System
open Advent_of_Code.FSharp.Utilities
open Advent_of_Code.Shared
open Advent_of_Code.Shared.Utilities

module ChallengeSolution02 =

    type WaypointColour =
        | Red = 0
        | Orange = 1
        | Yellow = 2
        | Green = 3
        | Blue = 4
        | Violet = 5

    module WaypointColour =
        let ofChar c =
            match c with
            | 'r' -> WaypointColour.Red
            | 'o' -> WaypointColour.Orange
            | 'y' -> WaypointColour.Yellow
            | 'g' -> WaypointColour.Green
            | 'b' -> WaypointColour.Blue
            | 'v' -> WaypointColour.Violet
            | _   -> failwith $"Unknown WaypointColour {c}"
        
        let numberOfColours = 6

    type Solution(getInput: unit -> string list, writeLine: string -> unit) =

        let readProgram() =
            (getInput()[0]).ToCharArray()
            |> Array.map WaypointColour.ofChar
            |> Array.toList

        let distanceToNext (currentPosition: WaypointColour) (instruction: WaypointColour) =
            if instruction = currentPosition then
                WaypointColour.numberOfColours
            else
                let difference = 
                    instruction - currentPosition
                    |> int

                difference
                |> modulo WaypointColour.numberOfColours

        let rec traverse (instructions: WaypointColour list) (distance: int) (currentPosition: WaypointColour) : int =
            match instructions with
            | [] -> distance
            | i :: remainingInstructions ->
                let newDistance = 
                    distanceToNext currentPosition i
                    |> (+) distance

                traverse remainingInstructions newDistance i

        let flattenGroupedInstruction skipFirst groupedInstruction =
            groupedInstruction
            |> snd
            |> fun x -> 
                if skipFirst then 
                    x - 1 
                else x
            |> (*) WaypointColour.numberOfColours

        let rec traverseWithReprogramming (groupedInstructions: (WaypointColour * int) list) (distance: int) (currentPosition: WaypointColour) : int =
            match groupedInstructions with
            | [] -> distance
            | instructions ->
                let nextInstruction, distanceToNext =
                    instructions
                    |> List.map (fun i -> i, distanceToNext currentPosition (fst i))
                    |> List.maxBy snd

                let newDistance =
                    distanceToNext
                    |> (+) (nextInstruction |> flattenGroupedInstruction true)
                    |> (+) distance

                let remainingInstructions = 
                    groupedInstructions 
                    |> List.filter (fun x -> x <> nextInstruction)

                traverseWithReprogramming remainingInstructions newDistance (fst nextInstruction)

        member _.SolveFirstPart() =
            let program = readProgram()
            let initialPosition = WaypointColour.Red
            let distanceTravelled = traverse program 0 initialPosition

            writeLine $"Result: {distanceTravelled}"

        member _.SolveSecondPart() : unit =
            let groupedInstructions = 
                readProgram()
                |> List.groupBy id
                |> List.map (fun (colour, waypoints) -> colour, waypoints |> List.length)

            let initialPosition = WaypointColour.Red
            let initialPositionDistance = 
                groupedInstructions 
                |> List.tryFind (fst >> (=) initialPosition)
                |> Option.map (flattenGroupedInstruction false)
                |> Option.defaultValue 0

            let groupedInstructions =
                groupedInstructions
                |> List.filter (fst >> (<>) initialPosition)

            let distanceTravelled = traverseWithReprogramming groupedInstructions initialPositionDistance initialPosition

            writeLine $"Result: {distanceTravelled}"

    type ChallengeSolution02(console: IConsole, reader: ISolutionReader<ChallengeSolution02>) =
        inherit ChallengeSolution<ChallengeSolution02>(console, reader)

        let solution = Solution(reader.ReadLines >> List.ofArray, console.WriteLine)

        override this.SolveFirstPart() = solution.SolveFirstPart()
        override this.SolveSecondPart() = solution.SolveSecondPart()
