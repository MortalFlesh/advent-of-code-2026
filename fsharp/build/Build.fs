open Alma.Build
open Utils

[<EntryPoint>]
let main args =
    args |> Args.init

    Targets.init {
        Project = {
            Name = "Advent of Code"
            Summary = "Advent of code 2026."
            Git = Git.init ()
        }
        Specs = Spec.defaultConsoleApplication [
            OSX
            // Windows
        ]
    }

    args |> Args.run
