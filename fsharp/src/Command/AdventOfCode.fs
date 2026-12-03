namespace MF.AdventOfCode.Command

[<RequireQualifiedAccess>]
module AdventOfCode =
    open System.IO
    open Feather.ConsoleApplication
    open MF.AdventOfCode.Console
    open Feather.ErrorHandling
    open Feather.ErrorHandling.Result.Operators
    open MF.Utils

    // todo - add more days here ...

    let isDebug = false
    let debug (msg: string) = if isDebug then printf "%s" msg
    let debugN (msg: string) = if isDebug then printfn "%s" msg

    [<RequireQualifiedAccess>]
    module private Day1 =
        let task1 (input: string list) =
            input
            |> List.choose Int.tryParse
            |> List.groupBy id
            |> List.sortByDescending (snd >> List.length)
            //|> tee (printfn "grouped.sorted: %A")
            |> List.map fst
            |> function
                | [] | [_] | [_;_] -> []
                | one :: two :: three :: _ -> [ one; two; three ]
            //|> tee (printfn "top3: %A")
            |> List.fold ( * ) 1

        let task2 (input: string list) =
            input
            |> List.choose Int.tryParse
            |> List.groupBy id
            |> List.sortBy (snd >> List.length)
            //|> tee (printfn "grouped.sorted: %A")
            |> List.map fst
            |> function
                | [] | [_] | [_;_] -> []
                | one :: two :: three :: _ -> [ one; two; three ]
            //|> tee (printfn "top3: %A")
            |> List.fold ( * ) 1

    [<RequireQualifiedAccess>]
    module private Day2 =
        // red -> r, orange -> o, yellow -> y, green -> g, blue -> b, violet -> v
        let waypoints = "roygbv"
        let waypointsMap = Map.ofList [
            'r', 0
            'o', 1
            'y', 2
            'g', 3
            'b', 4
            'v', 5
        ]

        type Instruction = char
        type Instructions = Instruction list
        type Distance = int

        let task1 (input: string list) =
            let instructions =
                match input with
                | [] -> failwith "Empty input"
                | instructions :: _ -> instructions |> String.toCharList

            if instructions.Length < 20 then
                printfn "Instructions: %s" (instructions |> String.ofCharList)

            let directDistance target current =
                debug "[D] "
                let currentI = waypointsMap[current] |> tee (sprintf "%A[%A] -> " current >> debug)
                let targetI = waypointsMap[target] |> tee (sprintf "%A[%A]" target >> debug)

                let distance = targetI - currentI

                if distance <= 0 then distance + waypoints.Length
                else distance
                |> tee (sprintf " = %A" >> debugN)

            let start = 'r'
            let distance =
                let rec travel: (Instructions * Instruction * Distance) -> Distance = function
                    | [], _, distance -> distance |> tee (printfn "No more instructions -> %d")
                    | next :: instructions, current, distance ->
                        travel (instructions, next, distance + directDistance next current)
                        |> tee (sprintf "%A -> %A = %A" current next >> debugN)

                travel (instructions, start, 0)

            distance

        let (=>) a b = a, b

        let furthestWaypoints = Map.ofList [
            'r' => ['r'; 'v'; 'b'; 'g'; 'y'; 'o']
            'o' => ['o'; 'r'; 'v'; 'b'; 'g'; 'y']
            'y' => ['y'; 'o'; 'r'; 'v'; 'b'; 'g']
            'g' => ['g'; 'y'; 'o'; 'r'; 'v'; 'b']
            'b' => ['b'; 'g'; 'y'; 'o'; 'r'; 'v']
            'v' => ['v'; 'b'; 'g'; 'y'; 'o'; 'r']
        ]

        let task2 (input: string list) =
            let instructions =
                match input with
                | [] -> failwith "Empty input"
                | instructions :: _ -> instructions |> String.toCharList

            if instructions.Length < 20 then
                printfn "Instructions: %s" (instructions |> String.ofCharList)

            let directDistance target current =
                debug "[D] "
                let currentI = waypointsMap[current] |> tee (sprintf "%A[%A] -> " current >> debug)
                let targetI = waypointsMap[target] |> tee (sprintf "%A[%A]" target >> debug)

                let distance = targetI - currentI

                if distance <= 0 then distance + waypoints.Length
                else distance
                |> tee (sprintf " = %A" >> debugN)

            let (|Furthest|_|) (current: Instruction): Instructions -> Instructions option = function
                | [] -> Some []
                | [ onlyOne ] -> Some [ onlyOne ]
                | instructions ->
                    let indexOfFurthestAvailableWaypoint =
                        furthestWaypoints[current]
                        |> List.pick (fun wp -> instructions |> List.tryFindIndex ((=) wp))

                    instructions[indexOfFurthestAvailableWaypoint] :: (instructions |> List.removeAt indexOfFurthestAvailableWaypoint)
                    |> tee (sprintf "Reordered: %A" >> debugN)
                    |> Some

            let start = 'r'
            let distance =
                let rec travel: (Instructions * Instruction * Distance) -> Distance = fun (instructions, current, distance) ->
                    match instructions, current, distance with
                    | [], _, distance -> distance |> tee (printfn "No more instructions -> %d")
                    | Furthest current (next :: instructions), current, distance ->
                        travel (instructions, next, distance + directDistance next current)
                        |> tee (sprintf "%A -> %A = %A" current next >> debugN)

                    | _ -> distance |> tee (failwithf "Fallback! %A")

                travel (instructions, start, 0)

            distance

    [<RequireQualifiedAccess>]
    module private Day3 =
        /// Position of the tree (`x` * `y`)
        type Position = int * int
        type TreeMap = Map<Position, Position>

        let dump (maxX, maxY) (map: TreeMap) =
            for y in 0 .. maxY do
                for x in 0 .. maxX do
                    map
                    |> Map.tryFind (x, y)
                    |> Option.map (fun _ -> "#")
                    |> Option.defaultValue "."
                    |> printf "%s"
                printfn ""

        let task1 (input: string list) =
            let maxY = input.Length - 1
            let maxX = input[0].Length - 1

            let treeMap: TreeMap =
                input
                |> List.mapi (fun y line ->
                    line
                    |> String.toCharList
                    |> List.mapi (fun x item -> x, item)
                    |> List.choose(function
                        | x, '#' -> Some ((x, y), (x, y))
                        | _ -> None
                    )
                )
                |> List.concat
                |> Map.ofList

            if maxY < 10 then dump (maxX, maxY) treeMap

            /// Count rectangles in the tree map, where `a` is the given position (`x, y`)
            ///
            /// a - b
            /// |   |
            /// c - d
            let rec countRectangles (map: TreeMap): Position -> int = fun (aX, aY as a) ->
                debugN <| sprintf "\nChecking: a[%d, %d]" aX aY
                seq {
                    for bX in aX + 1 .. maxX do
                        if map |> Map.containsKey(bX, aY) then yield bX, aY, bX - aX
                }
                |> Seq.choose (fun (bX, bY, lineLength) ->
                    maybe {
                        debug <| sprintf " -<%d>- b[%d, %d]" lineLength bX bY
                        let! cX, cY = map |> Map.tryFind (aX, aY + lineLength)
                        debug <| sprintf " c[%d, %d]" cX cY
                        let! dX, dY = map |> Map.tryFind (bX, bY + lineLength)
                        debugN <| sprintf " d[%d, %d]" dX dY

                        return 1
                    }
                    |> Option.teeNone (fun _ -> debugN " -")
                )
                |> Seq.sum

            let countRectangles map =
                let countRectangles = countRectangles map

                [
                    for y in 0 .. maxY do
                        for x in 0 .. maxY do
                            let isRectangle =
                                map
                                |> Map.tryFind (x, y)
                                |> Option.map countRectangles
                                |> Option.defaultValue 0

                            if isRectangle > 0 then
                                debugN <| sprintf "[%d, %x] -> rectangle" x y

                            isRectangle
                ]
                |> List.sum

            countRectangles treeMap

        let task2 (input: string list) =
            let maxY = input.Length - 1
            let maxX = input[0].Length - 1

            let treeMap: TreeMap =
                input
                |> List.mapi (fun y line ->
                    line
                    |> String.toCharList
                    |> List.mapi (fun x item -> x, item)
                    |> List.choose(function
                        | x, '#' -> Some ((x, y), (x, y))
                        | _ -> None
                    )
                )
                |> List.concat
                |> Map.ofList

            if maxY < 10 then dump (maxX, maxY) treeMap

            /// Count rectangles in the tree map, where `a` is the given position (`x, y`)
            /// This function also allows rotated rectangles
            ///
            /// a - b
            /// |   |
            /// c - dm
            let rec countRectangles (map: TreeMap): Position -> int = fun (aX, aY as a) ->
                debugN <| sprintf "\nChecking: a[%d, %d]" aX aY
                seq {
                    // b in line - length in line only
                    for bX in aX + 1 .. maxX do
                        let possibleB = bX, aY
                        if map |> Map.containsKey possibleB then yield possibleB, bX - aX, (bX - aX, 0)

                    // max possible Length in the angle (so it fits the map)
                    let maxL = maxX - 1
                    debugN <| sprintf "max L: %d" maxL

                    // rotations - length in different angle
                    for l in 1 .. maxL do
                        let rotations =
                            [
                                let x = l
                                let y = l

                                yield x, y

                                let mutable loopX = x
                                while loopX > 1 do
                                    loopX <- loopX - 1
                                    yield loopX, y

                                let mutable loopY = y
                                while loopY > 1 do
                                    loopY <- loopY - 1
                                    yield x, loopY
                            ]

                        for rX, rY in rotations do
                            let bX, bY as possibleB = aX + rX, aY + rY
                            debugN <| sprintf "L:%d | R:[%d, %d] -> b? [%d, %d]" l rX rY bX bY

                            if map |> Map.containsKey possibleB then yield possibleB, l, (bX - aX, bY - aY)
                }
                |> Seq.choose (fun ((bX, bY), l, (lX, lY)) ->
                    maybe {
                        debug <| sprintf " -<%d, %d>(L:%d)- b[%d, %d]" lX lY l bX bY
                        let! cX, cY = map |> Map.tryFind (aX - lY, aY + lX) // todo: C a pak D se musi pocitat jinak, protoze se posouvaji na druhou stranu
                        debug <| sprintf " c[%d, %d]" cX cY
                        let! dX, dY = map |> Map.tryFind (bX - lY, bY + lX)
                        debugN <| sprintf " d[%d, %d]" dX dY

                        return 1
                    }
                    |> Option.teeNone (fun _ -> debugN " -")
                )
                |> Seq.sum

            let countRectangles map =
                let countRectangles = countRectangles map

                [
                    for y in 0 .. maxY do
                        for x in 0 .. maxY do
                            let isRectangle =
                                map
                                |> Map.tryFind (x, y)
                                |> Option.map countRectangles
                                |> Option.defaultValue 0

                            if isRectangle > 0 then
                                debugN <| sprintf "[%d, %x] -> rectangle" x y

                            isRectangle
                ]
                |> List.sum

            countRectangles treeMap

    [<RequireQualifiedAccess>]
    module private DayExample =
        let task1 (input: string list) =
            input
            |> List.choose Int.tryParse
            |> Seq.sum

        let task2 (input: string list) =
            input
            |> List.choose Int.tryParse64
            |> List.filter (fun i -> i % int64 2 = 0)
            |> Seq.sum

    // --- end of days ---

    let args = [
        Argument.required "day" "A number of a day you are running"
        Argument.required "input" "Input data file path"
        Argument.optional "expectedResult" "Expected result" None
    ]

    let private err = CommandError.Message >> ConsoleApplicationError.CommandError

    let execute = ExecuteResult <| fun (input, output) -> result {
        output.Title "Advent of Code 2026"

        let expected =
            input
            |> Input.Argument.asString "expectedResult"
            |> Option.map (fun expected ->
                if expected |> File.Exists
                    then expected |> FileSystem.readContent |> String.trim ' '
                    else expected
            )

        let day = input |> Input.Argument.asInt "day" |> Option.defaultValue 1

        let! file =
            input
            |> Input.Argument.asString "input"
            |> Result.ofOption (err "Missing input file")

        let inputLines =
            file
            |> FileSystem.readLines

        let firstPuzzle =
            match input with
            | Input.Option.Has "second-puzzle" _ -> false
            | _ -> true

        let handleResult f dayResult = result {
            match expected with
            | Some expected ->
                do! dayResult |> Assert.eq (f expected) <@> err
                output.Success "Done"
                return ExitCode.Success
            | _ ->
                output.Warning("Result value is %A", dayResult)
                return ExitCode.Error
        }

        match day with
        | 0 ->
            let result =
                if firstPuzzle
                then inputLines |> DayExample.task1 |> int64
                else inputLines |> DayExample.task2

            return! handleResult int64 result

        | 1 ->
            let result =
                if firstPuzzle
                then inputLines |> Day1.task1
                else inputLines |> Day1.task2

            return! handleResult int64 result

        | 2 ->
            let result =
                if firstPuzzle
                then inputLines |> Day2.task1
                else inputLines |> Day2.task2

            return! handleResult int64 result

        | 3 ->
            let result =
                if firstPuzzle
                then inputLines |> Day3.task1
                else inputLines |> Day3.task2

            return! handleResult int64 result

        | day ->
            return! sprintf "Day %A is not ready yet." day |> err |> Error
    }
