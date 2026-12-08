module Advent_of_Code.FSharp.Utilities

open System
open System.Text.RegularExpressions

// https://www.fssnip.net/4o/title/High-precedence-right-associative-backward-pipe
let inline (^<|) f a = f a

let swap (a: 'a byref) (b: 'a byref) =
    let temp = a
    a <- b
    b <- temp

let failwithMalformedInput() = failwith "Malformed input"

let modulo m n = 
    let remainder = n % m

    if remainder < 0 then 
        remainder + m
    else 
        remainder

let inline countIf boolValue =
    if boolValue then 1 else 0

module Seq =
    let countWhere predicate =
        Seq.sumBy (predicate >> countIf)

    let asPairPermutations (sequence: 'a seq) : ('a * 'a) seq =
        let arr = Seq.toArray sequence

        seq {
            for i in 0 .. arr.Length - 1 do
                for j in 0 .. arr.Length - 1 do
                    if i <> j then
                        yield arr[i], arr[j]
        }

module List =
    let countWhere predicate =
        List.sumBy (predicate >> countIf)

    let asPairPermutations list =
        list |> Seq.asPairPermutations |> List.ofSeq

    let allButLast list =
        List.take (max 0 (List.length list - 1)) list

    let allPairsBidirectional list1 list2 =
        List.allPairs list1 list2
        @ List.allPairs list2 list1

let (|Regex|_|) pattern input =
    let result = Regex.Match(input, pattern)

    match result.Success with
    | false -> None
    | true ->
        result.Groups
        |> Seq.cast<Group>
        |> Seq.skip 1
        |> Seq.map _.Value
        |> Seq.toList
        |> Some

let (|StartsWith|_|) (string: string) (input: string) =
    if input.StartsWith string then
        input.Remove(0, string.Length) |> Some
    else
        None

module Int =
    type Base =
        | Binary
        | Octal
        | Decimal
        | Hexadecimal

    module Base =
        let toInt = function
            | Binary -> 2
            | Octal -> 8
            | Decimal -> 10
            | Hexadecimal -> 16

    let toBase (b: Base) (x: int) =
        Convert.ToString(x, b |> Base.toInt)

module Float =
    let toIntRounded : float -> int =
        round >> int

module String =
    let split (separator: char) (s: string) =
        s.Split separator

    let splitByString (separator: string) (s: string) =
        s.Split separator

    let tryParseInt : string -> int option =
        Int32.TryParse
        >> function
            | true, value -> Some value
            | false, _    -> None

    let parseInt : string -> int =
        Int32.Parse

    let replace (toReplace: char) (replacement: char) (s: string) =
        s.Replace(toReplace, replacement)

    let ofSeq : char seq -> string =
        Array.ofSeq 
        >> System.String

    let rev : string -> string =
        Seq.rev 
        >> ofSeq

module CharList =

    let toString =
        List.toArray
        >> System.String

    let ofString : string -> char list =
        Seq.toList
        
    let tryParseInt : char list -> int option =
        toString >> String.tryParseInt

    let parseInt : char list -> int =
        toString >> String.parseInt

    let ofInt : int -> char list =
        string >> ofString

module Option =
    let failwith message =
        Option.defaultWith (fun _ -> failwith message)

[<AutoOpen>]
module Coordinates =
    type Row = 
        | Row of int
        static member (-) (Row a, Row b) = Row (a - b)
        static member (+) (Row a, Row b) = Row (a + b)
        static member (+) (Row a, scalar: int) = Row (a + scalar)
        static member (*) (Row a, scalar: int) = Row (a * scalar)
        static member (/) (Row a, scalar: int) = Row (a / scalar)
        member this.Value = this |> fun (Row value) -> value

    type Col = 
        | Col of int
        static member (-) (Col a, Col b) = Col (a - b)
        static member (+) (Col a, Col b) = Col (a + b)
        static member (+) (Col a, scalar: int) = Col (a + scalar)
        static member (*) (Col a, scalar: int) = Col (a * scalar)
        static member (/) (Col a, scalar: int) = Col (a / scalar)
        member this.Value = this |> fun (Col value) -> value
