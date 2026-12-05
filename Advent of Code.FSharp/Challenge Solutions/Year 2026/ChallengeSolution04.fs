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

    let getColoursForIndex (index: int) (barcode: string) =
        if barcode[index] = WildcardColour then
            allColours
        else
            barcode[index] |> List.singleton

    let rec getPossibleWildcardColours (index: int) (patternLength: int) (barcode: string) =
        let rec innerLoop index possibleColours =
            if index >= barcode.Length || possibleColours |> List.isEmpty then
                possibleColours
            else
                let validColours =
                    if barcode[index] = WildcardColour then
                        possibleColours
                    else
                        possibleColours
                        |> List.filter ((=) barcode[index])
                
                innerLoop (index + patternLength) validColours
        
        innerLoop index allColours

    let tryGetRepeatingPattern (barcode: string) (patternLength: int) =
        let rec innerLoop index pattern =
            if index >= patternLength then
                pattern
                |> List.rev
                |> Array.ofList
                |> System.String
                |> Some
            else
                match getPossibleWildcardColours index patternLength barcode with
                | colour :: _ -> innerLoop (index + 1) (colour :: pattern)
                | [] -> None
    
        innerLoop 0 []

    let rec getMinRepeatingPattern (barcode: string) =
        Seq.init barcode.Length ((+) 1)
        |> Seq.tryPick (tryGetRepeatingPattern barcode)
        |> Option.defaultWith (fun _ -> failwith $"No pattern found for barcode {barcode}")

    type Solution(getInput: unit -> string list, writeLine: string -> unit) =
        member _.SolveFirstPart() =
            let totalInstructions = 
                getInput()
                |> List.filter ((<>) String.Empty)
                |> List.sumBy (
                    getMinRepeatingPattern
                    >> String.length)

            writeLine $"Result: {totalInstructions}"

        member _.SolveSecondPart() : unit =
            let totalInstructions = 
                getInput()
                |> String.concat String.Empty
                |> getMinRepeatingPattern
                |> String.length

            writeLine $"Result: {totalInstructions}"

    type ChallengeSolution04(console: IConsole, reader: ISolutionReader<ChallengeSolution04>) =
        inherit ChallengeSolution<ChallengeSolution04>(console, reader)

        let solution = Solution(reader.ReadLines >> List.ofArray, console.WriteLine)

        override this.SolveFirstPart() = solution.SolveFirstPart()
        override this.SolveSecondPart() = solution.SolveSecondPart()
