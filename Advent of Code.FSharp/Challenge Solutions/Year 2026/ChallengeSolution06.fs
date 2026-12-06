// Task: https://adventofcode.com/2026/day/6

namespace Advent_of_Code.FSharp.Challenge_Solutions.Year_2026

open System
open Advent_of_Code.FSharp.Utilities
open Advent_of_Code.Shared
open Advent_of_Code.Shared.Utilities
open System.Collections.Generic

module ChallengeSolution06 =

    type LightId = LightId of int
    type LightGrid = Map<LightId, Set<LightId>>

    module LightId =
        let ofString = String.parseInt >> LightId
        let value (LightId value) = value

    let orientationFunctions =
        [ 
            for swap in [false; true] do
                for rowSign in [-1; 1] do
                    for colSign in [-1; 1] do
                        yield fun (row: Row, col: Col) ->
                            match swap with
                            | true -> Row (col.Value * rowSign), Col (row.Value * colSign)
                            | false -> row * rowSign, col * colSign
        ]
    
    module InputParsing =
        let parseConnectionLine line =
            let inputParts = line |> String.split '-'
            let lightId = inputParts[0] |> LightId.ofString
            let connections =
                inputParts[1]
                |> String.split ','
                |> List.ofArray
                |> List.map LightId.ofString

            lightId, connections

        let readLightGrid : string list -> LightGrid =
            List.map parseConnectionLine
            >> List.collect (fun (lightId, connections) -> 
                List.allPairsBidirectional [lightId] connections)
            >> List.groupBy fst
            >> List.map (fun (lightId, connections) ->
                lightId, connections |> Seq.map snd |> Set)
            >> Map

        let parseCoordLine line =
            let inputParts = line |> String.split '|'
            let lightId = inputParts[0] |> LightId.ofString
            let coords =
                inputParts[1]
                |> String.split(',')
                |> Array.map String.parseInt

            lightId, (Row coords[0], Col coords[1])

        let readCoordSection coordSection : LightId * (LightId * (Row * Col)) list =
            let lightToFind = coordSection |> List.head |> LightId.ofString
            let coordinates =
                coordSection
                |> List.tail
                |> List.map parseCoordLine

            lightToFind, coordinates

        let splitInputSections input =
            match input |> List.tryFindIndex String.IsNullOrWhiteSpace with
            | Some index ->
                let coordsSection, gridSection = input |> List.splitAt index
                coordsSection, List.tail gridSection
            | None ->
                [], input

        let readLightGridOnly =
            splitInputSections
            >> snd
            >> readLightGrid
            
        let parseWholeInput input =
            let coordInput, gridInput = input |> splitInputSections
            let targetLightId, coordinates = coordInput |> readCoordSection
            let lightGrid = gridInput |> readLightGrid

            targetLightId, coordinates, lightGrid

    type Solution(getInput: unit -> string list, writeLine: string -> unit) =

        let getEdgeLights (lightGrid: LightGrid) =
            let isEdge _lightId connections =
                Set.count connections < 4

            lightGrid
            |> Map.filter isEdge
            |> Map.keys
            |> Set

        let getCorners (lightGrid: LightGrid) =
            let isCorner _lightId connections =
                Set.count connections = 2

            lightGrid
            |> Map.filter isCorner
            |> Map.keys
            |> Seq.toList

        let getNeighbours (lightGrid: LightGrid) =
            Seq.collect (fun id -> lightGrid[id])
            >> Set.ofSeq

        let findMiddlePoint (lightGrid: LightGrid) =
            let rec bfs visited frontier =
                let visited = Set.union visited frontier

                if frontier.IsEmpty then
                    None
                elif frontier.Count = 1 then
                    frontier |> Seq.exactlyOne |> Some
                else
                    let nextFrontier =
                        frontier
                        |> getNeighbours lightGrid
                        |> Set.difference <| visited

                    bfs visited nextFrontier

            let edgeLights = getEdgeLights lightGrid
            bfs Set.empty edgeLights

        let getRelativeDistances (lightGrid: LightGrid) (startingCorner: LightId) =
            let rec bfs (distance: int) (visited: Map<LightId,int>) (frontier: Set<LightId>) =
                if frontier.IsEmpty then
                    visited
                else
                    let visited = 
                        frontier
                        |> Set.fold (fun acc id -> Map.add id distance acc) visited

                    let nextFrontier =
                        frontier
                        |> getNeighbours lightGrid
                        |> Set.filter (fun id -> Map.containsKey id visited |> not)

                    bfs (distance + 1) visited nextFrontier

            bfs 0 Map.empty (startingCorner |> Set.singleton)

        let computeRelativeCoordinates (width: int) (distanceLeft: int) (distanceRight: int) =
            let row = (distanceLeft + distanceRight - width) / 2
            let col = distanceLeft - row

            Row row, Col col

        let findRelativeCoordinates (lightGrid: LightGrid) =
            let getRelativeDistances = getRelativeDistances lightGrid

            let corners = getCorners lightGrid

            let topLeft = List.head corners
            let fromLeft = getRelativeDistances topLeft

            let topRight = 
                corners
                |> List.tail
                |> List.minBy (fun id -> fromLeft[id]) // Don't pick the diagonal
            let fromRight = getRelativeDistances topRight
            
            let width = fromLeft[topRight]
            fromLeft
            |> Map.map (fun id distanceLeft -> 
                let distanceRight = fromRight[id]
                computeRelativeCoordinates width distanceLeft distanceRight)

        let findCoordinates 
            (relativeCoordinates: Map<LightId, Row * Col>)
            (knownCoords: (LightId * (Row * Col)) list)
            (targetLightId: LightId) =
            let anchorId, (realRow, realCol) = knownCoords |> List.head
            let anchorRow, anchorCol = relativeCoordinates[anchorId]

            orientationFunctions
            |> List.choose (fun orient ->
                let transform (row: Row, col: Col) =
                    let rowModifier, colModifier = orient (row - anchorRow, col - anchorCol)
                    realRow + rowModifier, realCol + colModifier

                let isValid =
                    knownCoords
                    |> List.forall (fun (id, coords) -> transform relativeCoordinates[id] = coords)

                if isValid then
                    relativeCoordinates[targetLightId]
                    |> transform
                    |> Some
                else
                    None
            )
            |> List.distinct // Multiple valid orientations are possible, but they should all yield the same target coordinates.
            |> List.exactlyOne

        member _.SolveFirstPart() =
            let lightGrid = 
                getInput() 
                |> InputParsing.readLightGridOnly

            let middlePoint =
                lightGrid 
                |> findMiddlePoint
                |> Option.failwith $"No middle point found"
                |> LightId.value

            writeLine $"Result: {middlePoint}"

        member _.SolveSecondPart() : unit =
            let targetLightId, knownCoordinates, lightGrid = 
                getInput() 
                |> InputParsing.parseWholeInput

            let relativeCoordinateMap = findRelativeCoordinates lightGrid
            let (Row row, Col col) = findCoordinates relativeCoordinateMap knownCoordinates targetLightId

            writeLine $"Result: {row},{col}"

    type ChallengeSolution06(console: IConsole, reader: ISolutionReader<ChallengeSolution06>) =
        inherit ChallengeSolution<ChallengeSolution06>(console, reader)

        let solution = Solution(reader.ReadLines >> List.ofArray, console.WriteLine)

        override this.SolveFirstPart() = solution.SolveFirstPart()
        override this.SolveSecondPart() = solution.SolveSecondPart()
