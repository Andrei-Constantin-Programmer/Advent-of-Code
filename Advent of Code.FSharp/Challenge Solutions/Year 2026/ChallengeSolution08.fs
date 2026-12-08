// Task: https://adventofcode.com/2026/day/8

namespace Advent_of_Code.FSharp.Challenge_Solutions.Year_2026

open System
open Advent_of_Code.FSharp.Utilities
open Advent_of_Code.Shared
open Advent_of_Code.Shared.Utilities

module ChallengeSolution08 =

    type Seed = Seed of string

    type Solution(getInput: unit -> string list, writeLine: string -> unit) =

        let parseInput (input: string list) =
            let seed = 
                match input[0] with
                | StartsWith "Seed: " seed -> Seed seed 
                | _ -> failwithMalformedInput()

            let startIndex = 
                match input[1] with
                | StartsWith "Password start: " index -> index |> String.parseInt
                | _ -> failwithMalformedInput()

            let passwordLength = 
                match input[2] with
                | StartsWith "Password length: " index -> index |> String.parseInt
                | _ -> failwithMalformedInput()

            seed, startIndex, passwordLength

        let extendSeed (Seed seed) seedLengthRequired =
            let rec processPasswordStep (seed: string) step =
                if seed.Length >= seedLengthRequired then
                    seed
                else
                    let stringAddition =
                        seed.Substring(step, step + 1)
                        |> String.rev

                    processPasswordStep (seed + stringAddition) (step + 1)

            (processPasswordStep seed 0) |> Seed

        let sumOfIntegers x =
            x * (x + 1L) / 2L

        let getStepNumberForIndex (index: int64) =
            let delta = 1L + 8L * index |> double
            let estimatedTriangularRoot = (-1.0 + sqrt delta) / 2.0 |> int64

            [
                estimatedTriangularRoot + 1L
                estimatedTriangularRoot
                estimatedTriangularRoot - 1L
            ]
            |> List.find (sumOfIntegers >> (>=) index)

        let getFromSeedAtIndex (Seed seed) =
            let seedLength = seed.Length |> int64

            let rec find (index: int64) =
                if index < seedLength then
                    seed[index |> int]
                else
                    let relativeIndex = index - seedLength
                    let step = getStepNumberForIndex relativeIndex
                    let offset = relativeIndex - (sumOfIntegers step)
                    let sourceEndIndex = step * 2L

                    find (sourceEndIndex - offset)

            find

        member _.SolveFirstPart() =
            let seed, startIndex, passwordLength =
                getInput() |> parseInput
            
            let (Seed extendedSeed) = extendSeed seed (startIndex + passwordLength)

            let password = extendedSeed.Substring(startIndex - 1, passwordLength)

            writeLine $"Result: {password}"

        member _.SolveSecondPart() : unit =
            let startIndexModifier = 100000000000000L

            let seed, startIndex, passwordLength =
                getInput() |> parseInput

            let startIndex : int64 = startIndexModifier + (int64 startIndex) - 1L
            let endIndex = startIndex + (int64 passwordLength) - 1L

            let passwordIndices = [startIndex..endIndex]
            
            let password =
                passwordIndices
                |> List.map (getFromSeedAtIndex seed)
                |> String.ofSeq
                |> Seed

            writeLine $"Result: {password}"

    type ChallengeSolution08(console: IConsole, reader: ISolutionReader<ChallengeSolution08>) =
        inherit ChallengeSolution<ChallengeSolution08>(console, reader)

        let solution = Solution(reader.ReadLines >> List.ofArray, console.WriteLine)

        override this.SolveFirstPart() = solution.SolveFirstPart()
        override this.SolveSecondPart() = solution.SolveSecondPart()
