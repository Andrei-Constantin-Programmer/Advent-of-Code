// Task: https://adventofcode.com/2026/day/5

namespace Advent_of_Code.FSharp.Challenge_Solutions.Year_2026

open System
open Advent_of_Code.FSharp.Utilities
open Advent_of_Code.Shared
open Advent_of_Code.Shared.Utilities
open System.Collections.Generic
open Advent_of_Code.FSharp.Utilities.Int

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
        | Regex @"^\[/(\d)\]$"  [digit] -> 
            digit 
            |> int
            |> function
            | 0 -> failwith $"Cannot divide by 0"
            | x -> DivideButton x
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
            |> fun value -> value / x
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
            |> Int.toBase Base.Octal
            |> CharList.ofString
            |> Some
        | BackspaceButton ->
            display
            |> List.allButLast
            |> function
                | [] -> None 
                | remaining -> Some remaining

    let getPossibleValues isValidDisplay maxPresses buttons =
        let rec bfs pressCount visited frontier =
            let visited = Set.union visited frontier

            if frontier.IsEmpty || (maxPresses |> Option.exists ((>=) pressCount)) then
                visited
            else
                let nextFrontier =
                    frontier
                    |> Seq.collect (fun display ->
                        let tryApply = tryApplyButton display
                        buttons |> List.choose tryApply)
                    |> Seq.filter isValidDisplay
                    |> Set.ofSeq
                    |> Set.difference <| visited

                bfs (pressCount + 1) visited nextFrontier

        bfs 0 Set.empty (initialDisplay |> Set.singleton)

    let sumDisplayValues =
        Seq.map CharList.parseInt
        >> Seq.sum

    type Solution(getInput: unit -> string list, writeLine: string -> unit) =
        member _.SolveFirstPart() =
            let maxPresses = Some 3
            let isValidDisplay = (fun _ -> true)

            let sum =
                getInput()[0]
                |> parseButtons
                |> getPossibleValues isValidDisplay maxPresses
                |> sumDisplayValues

            writeLine $"Result: {sum}"

        member _.SolveSecondPart() : unit =
            let maxPresses = None
            let maxDisplaySize = 4
            let isValidDisplay display =
                display |> List.length <= maxDisplaySize

            let sum =
                getInput()[0]
                |> parseButtons
                |> getPossibleValues isValidDisplay maxPresses
                |> sumDisplayValues

            writeLine $"Result: {sum}"

    type ChallengeSolution05(console: IConsole, reader: ISolutionReader<ChallengeSolution05>) =
        inherit ChallengeSolution<ChallengeSolution05>(console, reader)

        let solution = Solution(reader.ReadLines >> List.ofArray, console.WriteLine)

        override this.SolveFirstPart() = solution.SolveFirstPart()
        override this.SolveSecondPart() = solution.SolveSecondPart()
