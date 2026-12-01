// Task: https://adventofcode.com/2026/day/2

namespace Advent_of_Code.FSharp.Challenge_Solutions.Year_2026

open System
open Advent_of_Code.FSharp.Utilities
open Advent_of_Code.Shared
open Advent_of_Code.Shared.Utilities

module ChallengeSolution02 =
    type Solution(getInput: unit -> string list, writeLine: string -> unit) =
        member _.SolveFirstPart() =
            writeLine $"Result: {0}"

        member _.SolveSecondPart() : unit =
            writeLine $"Result: {0}"

    type ChallengeSolution02(console: IConsole, reader: ISolutionReader<ChallengeSolution02>) =
        inherit ChallengeSolution<ChallengeSolution02>(console, reader)

        let solution = Solution(reader.ReadLines >> List.ofArray, console.WriteLine)

        override this.SolveFirstPart() = solution.SolveFirstPart()
        override this.SolveSecondPart() = solution.SolveSecondPart()
