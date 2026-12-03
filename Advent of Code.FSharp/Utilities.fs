module Advent_of_Code.FSharp.Utilities

open System

// https://www.fssnip.net/4o/title/High-precedence-right-associative-backward-pipe
let inline (^<|) f a = f a

let parseInt : string -> int option =
    Int32.TryParse
    >> function
        | true, value -> Some value
        | false, _    -> None

let failwithMalformedInput() = failwith "Malformed input"

let modulo m n = (n % m + m) % m

let inline countIf boolValue =
    if boolValue then 1 else 0

module Seq =
    let countWhere predicate =
        Seq.sumBy (fun x -> if predicate x then 1 else 0)

    let asPermutations (sequence: 'a seq) : ('a * 'a) seq =
        let arr = Seq.toArray sequence

        seq {
            for i in 0 .. arr.Length - 1 do
                for j in 0 .. arr.Length - 1 do
                    if i <> j then
                        yield arr[i], arr[j]
        }

module List =
    let countWhere predicate =
        List.sumBy (fun x -> if predicate x then 1 else 0)

    let asPermutations list =
        list |> Seq.asPermutations |> List.ofSeq
