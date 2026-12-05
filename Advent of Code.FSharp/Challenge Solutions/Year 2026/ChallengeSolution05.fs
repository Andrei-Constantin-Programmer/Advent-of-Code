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
        | Regex @"[oct]"  [] -> OctalButton
        | Regex @"[bksp]" [] -> BackspaceButton
        | unknownPattern -> failwith $"Cannot parse button {unknownPattern}"

    let parseButtons =
        String.split ' '
        >> Array.map parseButton
        >> Array.toList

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

    let getPossibleValuesWithMaxPresses displayCondition maxPresses buttons =

        let valuesDiscovered = Dictionary<char list, int>()

        let rec innerLoop press display =
            match valuesDiscovered.TryGetValue display with
            | true, presses when presses <= press -> []
            | _ ->
                if display |> displayCondition |> not then
                    []
                elif press >= maxPresses then
                    valuesDiscovered[display] <- press
                    display |> List.singleton
                else
                    valuesDiscovered[display] <- press
                    
                    let nextPresses =
                        buttons
                        |> List.collect (fun button -> 
                            tryApplyButton button display
                            |> function
                            | None -> []
                            | Some nextDisplay -> innerLoop (press + 1) nextDisplay)

                    display :: nextPresses

        innerLoop 0 initialDisplay |> ignore

        valuesDiscovered.Keys |> Seq.toList

    let sumDisplayValues =
        List.map CharList.parseInt
        >> List.sum

    type Solution(getInput: unit -> string list, writeLine: string -> unit) =
        member _.SolveFirstPart() =
            let maxPresses = 3
            let sum =
                getInput()[0]
                |> parseButtons
                |> getPossibleValuesWithMaxPresses (fun _ -> true) maxPresses
                |> sumDisplayValues

            writeLine $"Result: {sum}"

        member _.SolveSecondPart() : unit =
            let maxDisplaySize = 4
            let sum =
                getInput()[0]
                |> parseButtons
                |> getPossibleValuesWithMaxPresses (List.length >> (>=) maxDisplaySize) Int32.MaxValue
                |> sumDisplayValues

            writeLine $"Result: {sum}"

    type ChallengeSolution05(console: IConsole, reader: ISolutionReader<ChallengeSolution05>) =
        inherit ChallengeSolution<ChallengeSolution05>(console, reader)

        let solution = Solution(reader.ReadLines >> List.ofArray, console.WriteLine)

        override this.SolveFirstPart() = solution.SolveFirstPart()
        override this.SolveSecondPart() = solution.SolveSecondPart()
