// Task: https://adventofcode.com/2026/day/5

namespace Advent_of_Code.FSharp.Challenge_Solutions.Year_2026

open System
open Advent_of_Code.FSharp.Utilities
open Advent_of_Code.Shared
open Advent_of_Code.Shared.Utilities
open System.Collections.Generic

module ChallengeSolution05 =

    let initialDisplay = ['0']

    type Button =
        | ValueButton of char
        | MultiplyButton of int
        | DivideButton of int
        | ReplaceButton of char * char
        | OctalButton
        | BackspaceButton

    let parseButton = function
        | Regex @"^\[(\d)\]$"   [digit] -> ValueButton    (digit[0])
        | Regex @"^\[\*(\d)\]$" [digit] -> MultiplyButton (digit |> int)
        | Regex @"^\[/(\d)\]$"  [digit] -> DivideButton   (digit |> int)
        | Regex @"^\[(\d)->(\d)\]$" [replace; replacement] -> 
            ReplaceButton (replace[0], replacement[0])
        | Regex @"^\[oct\]$"  [] -> OctalButton
        | Regex @"^\[bksp\]$" [] -> BackspaceButton
        | unknownPattern -> failwith $"Cannot parse button {unknownPattern}"

    let parseButtons =
        String.split ' '
        >> Array.map parseButton
        >> Array.toList

    let tryApplyButton (display: char list) button =
        match button with
        | ValueButton x ->
            match display with
            | ['0'] -> [x]
            | _ -> display @ [x]
            |> Some
        | MultiplyButton x ->
            display
            |> CharList.parseInt
            |> (*) x
            |> CharList.ofInt
            |> Some
        | DivideButton x ->
            display
            |> CharList.parseInt
            |> function
                | 0 -> None
                | value -> 
                    value / x
                    |> CharList.ofInt
                    |> Some
        | ReplaceButton (replace, replacement) ->
            display
            |> CharList.toString
            |> String.replace replace replacement
            |> CharList.ofString
            |> Some
        | OctalButton ->
            display
            |> CharList.parseInt
            |> Int.toBase 8
            |> CharList.ofString
            |> Some
        | BackspaceButton ->
            display
            |> List.allButLast
            |> fun list -> 
                if list.IsEmpty then 
                    None 
                else 
                    Some list

    let getPossibleValuesWithMaxPresses isValidDisplay maxPresses buttons =
        let rec bfs pressCount visited frontier =
            let visited = Set.union visited frontier

            if frontier.IsEmpty || pressCount >= maxPresses then
                visited
            else
                let nextFrontier =
                    frontier
                    |> Seq.collect (fun display ->
                        let tryApply = tryApplyButton display
                        buttons |> List.choose tryApply)
                    |> Set.ofSeq
                    |> Set.filter isValidDisplay
                    |> Set.difference <| visited

                bfs (pressCount + 1) visited nextFrontier

        bfs 0 Set.empty (initialDisplay |> Set.singleton)

    let sumDisplayValues =
        Seq.map CharList.parseInt
        >> Seq.sum

    type Solution(getInput: unit -> string list, writeLine: string -> unit) =
        member _.SolveFirstPart() =
            let maxPresses = 3
            let isValidDisplay = (fun _ -> true)

            let sum =
                getInput()[0]
                |> parseButtons
                |> getPossibleValuesWithMaxPresses isValidDisplay maxPresses
                |> sumDisplayValues

            writeLine $"Result: {sum}"

        member _.SolveSecondPart() : unit =
            let maxPresses = Int32.MaxValue
            let maxDisplaySize = 4
            let isValidDisplay = fun (list: 'a list) -> 
                list.Length <= maxDisplaySize

            let sum =
                getInput()[0]
                |> parseButtons
                |> getPossibleValuesWithMaxPresses isValidDisplay maxPresses
                |> sumDisplayValues

            writeLine $"Result: {sum}"

    type ChallengeSolution05(console: IConsole, reader: ISolutionReader<ChallengeSolution05>) =
        inherit ChallengeSolution<ChallengeSolution05>(console, reader)

        let solution = Solution(reader.ReadLines >> List.ofArray, console.WriteLine)

        override this.SolveFirstPart() = solution.SolveFirstPart()
        override this.SolveSecondPart() = solution.SolveSecondPart()
