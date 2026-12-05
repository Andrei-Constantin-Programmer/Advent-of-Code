// Task: https://adventofcode.com/2026/day/4

namespace Advent_of_Code.FSharp.Challenge_Solutions.Year_2026

open System
open Advent_of_Code.FSharp.Utilities
open Advent_of_Code.Shared
open Advent_of_Code.Shared.Utilities

module ChallengeSolution04 =

    [<Literal>]
    let WildcardColour = '?'

    let allColours = [ 'r'; 'o'; 'y'; 'g'; 'b'; 'v' ]

    let rec getWildcardCombinations index (patterns: (char list) list) (basePattern: string) =
        if index >= basePattern.Length then
            patterns
        else
            let combinations =
                if basePattern[index] <> WildcardColour then
                    patterns 
                    |> List.map (fun pattern -> pattern @ [basePattern[index]])
                else
                    patterns
                    |> List.collect (fun pattern -> allColours |> List.map (fun colour -> pattern @ [colour]))
            getWildcardCombinations (index + 1) combinations basePattern
            
    let repeatPattern (length: int) (pattern: string) =
        Array.init length (fun i -> pattern[i % pattern.Length])
        |> System.String

    let doesPatternMatchWholeBarcode (barcode: string) (pattern: string) =
        if pattern.Length > barcode.Length then
            false
        elif pattern = barcode then
            true
        else
            let lengthDiff = barcode.Length - pattern.Length

            let patternFullSize =
                if lengthDiff <> 0 then
                    repeatPattern (pattern.Length + lengthDiff) pattern
                else
                    pattern
            
            patternFullSize
            |> Seq.zip barcode
            |> Seq.forall (fun (pColor, bColor) -> pColor = bColor || pColor = WildcardColour)

    let rec getMinRepeatingPattern (index: int) (pattern: string) (barcode: string) =
        let patternsToCheck =
            barcode[0..index]
            |> getWildcardCombinations 0 (String.Empty |> Seq.toList |> List.singleton)
            |> List.map (Array.ofList >> System.String)

        match patternsToCheck |> List.tryFind (doesPatternMatchWholeBarcode barcode) with
        | Some successfulPattern -> successfulPattern
        | None -> getMinRepeatingPattern (index + 1) pattern barcode

    type Solution(getInput: unit -> string list, writeLine: string -> unit) =
        member _.SolveFirstPart() =
            let totalInstructions = 
                getInput()
                |> List.filter ((<>) String.Empty)
                |> List.sumBy (
                    getMinRepeatingPattern 0 String.Empty 
                    >> String.length)

            writeLine $"Result: {totalInstructions}"

        member _.SolveSecondPart() : unit =
            writeLine $"Result: {0}"

    type ChallengeSolution04(console: IConsole, reader: ISolutionReader<ChallengeSolution04>) =
        inherit ChallengeSolution<ChallengeSolution04>(console, reader)

        let solution = Solution(reader.ReadLines >> List.ofArray, console.WriteLine)

        override this.SolveFirstPart() = solution.SolveFirstPart()
        override this.SolveSecondPart() = solution.SolveSecondPart()
