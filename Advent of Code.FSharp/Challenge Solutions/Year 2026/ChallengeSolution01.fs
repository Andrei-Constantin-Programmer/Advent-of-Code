// Task: https://adventofcode.com/2026/day/1

namespace Advent_of_Code.FSharp.Challenge_Solutions.Year_2026

open System
open Advent_of_Code.FSharp.Utilities
open Advent_of_Code.Shared
open Advent_of_Code.Shared.Utilities

module ChallengeSolution01 =

    type ContainerId = ContainerId of int64

    type Solution(getInput: unit -> string list, writeLine: string -> unit) =

        let getFrequencyMap : ContainerId list -> Map<ContainerId, int> =
            List.countBy id >> Map.ofList

        let getProduct : ContainerId list -> int64 =
            List.map (fun (ContainerId x) -> x)
            >> List.fold (fun acc x -> acc * x) 1

        member _.SolveFirstPart() =
            let ids = 
                getInput()
                |> List.map (int64 >> ContainerId)

            let idsSortedByFrequency =
                ids 
                |> getFrequencyMap
                |> Map.toList
                |> List.sortByDescending snd
                |> List.map fst

            let contraptions = idsSortedByFrequency[0]
            let gizmos       = idsSortedByFrequency[1]
            let apparatuses  = idsSortedByFrequency[2]

            let product = getProduct [contraptions; gizmos; apparatuses]

            writeLine $"Result: {product}"

        member _.SolveSecondPart() : unit =
            let ids = 
                getInput()
                |> List.map (int64 >> ContainerId)

            let idsSortedByFrequency =
                ids 
                |> getFrequencyMap
                |> Map.toList
                |> List.sortBy snd
                |> List.map fst

            let thingamabobs = idsSortedByFrequency[0]
            let thingamajigs = idsSortedByFrequency[1]
            let screws       = idsSortedByFrequency[2]

            let product = getProduct [thingamabobs; thingamajigs; screws]

            writeLine $"Result: {product}"

    type ChallengeSolution01(console: IConsole, reader: ISolutionReader<ChallengeSolution01>) =
        inherit ChallengeSolution<ChallengeSolution01>(console, reader)

        let solution = Solution(reader.ReadLines >> List.ofArray, console.WriteLine)

        override this.SolveFirstPart() = solution.SolveFirstPart()
        override this.SolveSecondPart() = solution.SolveSecondPart()
