// Task: https://adventofcode.com/2025/day/9

namespace Advent_of_Code.FSharp.Challenge_Solutions.Year_2025

open System
open Advent_of_Code.Shared
open Advent_of_Code.Shared.Utilities

module ChallengeSolution09 =

    type Row = Row of int64
        with
        static member dist (Row row1) (Row row2) = abs (row1 - row2)
        static member midPoint (Row row1) (Row row2) = ((row1 + row2) |> double) / 2.0

    module Row =
        let value (Row r) = r

    type Col = Col of int64
        with
        static member dist (Col col1) (Col col2) = abs (col1 - col2)
        static member midPoint (Col col1) (Col col2) = ((col1 + col2) |> double) / 2.0

    module Col =
        let value (Col c) = c

    type Location = {
        Row: Row
        Col: Col
    }

    type Tile = private Tile of Location
    
    module Tile =
        let create loc = Tile loc
        let value (Tile tileLoc) = tileLoc

        let computeAreaBetweenTiles tile1 tile2 =
            let dimension1 = Row.dist tile1.Row tile2.Row + 1L
            let dimension2 = Col.dist tile1.Col tile2.Col + 1L
            dimension1 * dimension2

    type HorizontalMargin = {
        Row: Row
        ColStart: Col
        ColEnd: Col
    }

    type VerticalMargin = {
        Col: Col
        RowStart: Row
        RowEnd: Row
    }

    type OrthogonalPolygon = private {
        corners: Tile array
        horizontalMargins: HorizontalMargin list
        verticalMargins: VerticalMargin list
    } with
        member this.Corners = this.corners
        member this.HorizontalMargins = this.horizontalMargins
        member this.VerticalMargins = this.verticalMargins

    module OrthogonalPolygon =
        type Margin =
            | Vertical of VerticalMargin
            | Horizontal of HorizontalMargin

        let create cornerTiles =
            let corners = cornerTiles |> Array.ofList
            corners
            |> Array.mapi (fun index tile1 ->
                let tile2 = corners[(index + 1) % corners.Length]
                match tile1 |> Tile.value, tile2 |> Tile.value with
                | t1, t2 when t1.Row = t2.Row -> 
                    {
                        Row = t1.Row
                        ColStart = min t1.Col t2.Col
                        ColEnd = max t1.Col t2.Col
                    }
                    |> Horizontal
                    |> Some
                | t1, t2 when t1.Col = t2.Col ->
                    {
                        Col = t1.Col
                        RowStart = min t1.Row t2.Row
                        RowEnd = max t1.Row t2.Row
                    }
                    |> Vertical
                    |> Some
                | _ -> None
            )
            |> Array.fold (fun (hs, vs) marginOpt ->
                match marginOpt with
                | Some (Horizontal h) -> (h :: hs, vs)
                | Some (Vertical v) -> (hs, v :: vs)
                | _ -> (hs, vs)
                ) ([], [])
            |> fun (hs, vs) -> 
                {
                    corners = cornerTiles |> Array.ofList
                    horizontalMargins = hs
                    verticalMargins = vs
                }

        let doesRectangleIntersectMargins (polygon: OrthogonalPolygon) cornerTile1 cornerTile2 =
            let corner1, corner2 = cornerTile1 |> Tile.value, cornerTile2 |> Tile.value
            let minRow, maxRow = (min corner1.Row corner2.Row, max corner1.Row corner2.Row)
            let minCol, maxCol = (min corner1.Col corner2.Col, max corner1.Col corner2.Col)

            let intersectsVertical() =
                polygon.VerticalMargins
                |> List.exists (fun margin -> 
                    minCol < margin.Col && maxCol > margin.Col
                    && max margin.RowStart minRow < min margin.RowEnd maxRow
                )

            let intersectsHorizontal() =
                polygon.HorizontalMargins
                |> List.exists (fun margin -> 
                    minRow < margin.Row && maxRow > margin.Row
                    && max margin.ColStart minCol < min margin.ColEnd maxCol
                )

            intersectsVertical() || intersectsHorizontal()

        let isRectangleWithinMargins (polygon: OrthogonalPolygon) cornerTile1 cornerTile2 =
            let corner1, corner2 = cornerTile1 |> Tile.value, cornerTile2 |> Tile.value
            let centreRow = Row.midPoint corner1.Row corner2.Row
            let centreCol = Col.midPoint corner1.Col corner2.Col

            let corners = polygon.Corners
            corners
            |> Array.mapi (fun index tile1 ->
                let tile2 = corners[(index + 1) % corners.Length]
                let margin1, margin2 = tile1 |> Tile.value, tile2 |> Tile.value
                let mRow1, mCol1 = margin1.Row |> Row.value |> double, margin1.Col |> Col.value |> double
                let mRow2, mCol2 = margin2.Row |> Row.value |> double, margin2.Col |> Col.value |> double

                if (mRow1 > centreRow) = (mRow2 > centreRow) then
                    0
                else
                    let slope = (mCol2 - mCol1) / (mRow2 - mRow1)
                    let diffFromLeft = centreRow - mRow1
                    let colHit = mCol1 + diffFromLeft * slope
                    
                    if colHit > centreCol then
                        1
                    else
                        0
            )
            |> Array.sum
            |> fun marginsHit -> marginsHit % 2 = 1

    type Solution(getInput: unit -> string list, writeLine: string -> unit) =
        let getRedTiles() =
            getInput()
            |> List.map (fun line -> 
                line.Split(',', StringSplitOptions.TrimEntries) 
                |> Array.map int64
                |> fun coords -> {
                    Row = coords[0] |> Row
                    Col = coords[1] |> Col
                }
                |> Tile.create)

        let computeLargestAreaBetweenRedTiles isValidArea redTiles =
            redTiles
            |> List.mapi (fun i tile1 ->
                redTiles
                |> List.skip (i + 1)
                |> List.choose (fun tile2 -> 
                    if isValidArea tile1 tile2 then
                        (tile1, tile2)
                        |> fun (t1, t2) -> Tile.value t1, Tile.value t2
                        ||> Tile.computeAreaBetweenTiles
                        |> Some
                    else
                        None))
            |> List.concat
            |> List.max

        member _.SolveFirstPart() =
            let largestArea =
                getRedTiles()
                |> computeLargestAreaBetweenRedTiles (fun _ _ -> true)

            writeLine $"Largest area: {largestArea}"

        member _.SolveSecondPart() : unit =
            let redTiles = getRedTiles()
            let polygon = OrthogonalPolygon.create redTiles
            let isValidArea = fun corner1 corner2 -> 
                OrthogonalPolygon.isRectangleWithinMargins polygon corner1 corner2
                && not (OrthogonalPolygon.doesRectangleIntersectMargins polygon corner1 corner2)

            let largestArea =
                redTiles
                |> computeLargestAreaBetweenRedTiles isValidArea

            writeLine $"Largest area: {largestArea}"

    type ChallengeSolution09(console: IConsole, reader: ISolutionReader<ChallengeSolution09>) =
        inherit ChallengeSolution<ChallengeSolution09>(console, reader)

        let solution = Solution(reader.ReadLines >> List.ofArray, console.WriteLine)

        override this.SolveFirstPart() = solution.SolveFirstPart()
        override this.SolveSecondPart() = solution.SolveSecondPart()
