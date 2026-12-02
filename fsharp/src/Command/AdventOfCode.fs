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

        let isDebug = false
        let debug (msg: string) = if isDebug then printf "%s" msg
        let debugN (msg: string) = if isDebug then printfn "%s" msg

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

        | day ->
            return! sprintf "Day %A is not ready yet." day |> err |> Error
    }
