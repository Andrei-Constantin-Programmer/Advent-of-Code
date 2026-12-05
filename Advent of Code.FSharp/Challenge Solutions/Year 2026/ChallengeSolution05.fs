// Task: https://adventofcode.com/2026/day/5

namespace Advent_of_Code.FSharp.Challenge_Solutions.Year_2026

open System
open Advent_of_Code.FSharp.Utilities
open Advent_of_Code.Shared
open Advent_of_Code.Shared.Utilities

module ChallengeSolution05 =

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
        | Regex @"[oct]"  [] -> OctalButton
        | Regex @"[bksp]" [] -> BackspaceButton
        | unknownPattern -> failwith $"Cannot parse button {unknownPattern}"

    let tryApplyButton button (display: char list) =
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

    let getValueButtonValues =
        List.choose (function | ValueButton x -> Some x | _ -> None)

    let getPossibleValues maxPresses buttons =
        let rec innerLoop press (pressesSoFar: Button list) display =
            display ::
                (if press >= maxPresses then
                    []
                else
                    buttons
                    |> List.collect (fun button -> 
                        tryApplyButton button display
                        |> function
                        | None -> []
                        | Some nextDisplay -> innerLoop (press + 1) (pressesSoFar @ [button]) nextDisplay))

        innerLoop 0 [] ['0']

    type Solution(getInput: unit -> string list, writeLine: string -> unit) =
        member _.SolveFirstPart() =
            let sum =
                getInput()[0]
                |> String.split ' '
                |> Array.map parseButton
                |> Array.toList
                |> getPossibleValues 3
                |> List.map CharList.parseInt
                |> List.distinct
                |> List.sum

            writeLine $"Result: {sum}"

        member _.SolveSecondPart() : unit =
            writeLine $"Result: {0}"

    type ChallengeSolution05(console: IConsole, reader: ISolutionReader<ChallengeSolution05>) =
        inherit ChallengeSolution<ChallengeSolution05>(console, reader)

        let solution = Solution(reader.ReadLines >> List.ofArray, console.WriteLine)

        override this.SolveFirstPart() = solution.SolveFirstPart()
        override this.SolveSecondPart() = solution.SolveSecondPart()
