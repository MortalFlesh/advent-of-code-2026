Advent of Code 2026
===================

![Check](https://github.com/MortalFlesh/advent-of-code-2026/workflows/Check/badge.svg)

> A console app solving an [Advent of Code 2026](https://adventofcode.com/2026)

Solved twice, in F# and in Haskell. Both read the same inputs from `data/`.

```
data/       puzzle inputs shared by both languages (data/day<N>/input.txt)
fsharp/     F# console application (.NET 10)
haskell/    Haskell application (GHC + cabal)
```

All commands below are run from the repository root unless stated otherwise.

## F#

       ___      __                   __              ___       _____          __
      / _ | ___/ / _  __ ___   ___  / /_      ___   / _/      / ___/ ___  ___/ / ___
     / __ |/ _  / | |/ // -_) / _ \/ __/     / _ \ / _/      / /__  / _ \/ _  / / -_)
    /_/ |_|\_,_/  |___/ \__/ /_//_/\__/      \___//_/        \___/  \___/\_,_/  \__/


    -=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-

    Description:
        Runs an advent-of-code application.

    Usage:
        advent:run [options] [--] <day> <input> [<expectedResult>]

    Arguments:
        day             A number of a day you are running
        input           Input data file path
        expectedResult  Expected result

    Options:
        -s, --second-puzzle   Whether you are expecting a result of the second puzzle.
        -h, --help            Display this help message
        -q, --quiet           Do not output any message
        -V, --version         Display this application version
        -n, --no-interaction  Do not ask any interactive question
            --no-progress     Whether to disable all progress bars
            --no-ansi         Whether to disable all markup with ansi formatting
        -v|vv|vvv, --verbose  Increase the verbosity of messages

First task of the day
```shell
fsharp/bin/console advent:run 0 data/day0/input.txt
```

Second task of the day
```shell
fsharp/bin/console advent:run 0 data/day0/input.txt -s
```

NOTE: this will only output the result, if you want to validate directly pass a third argument.

### Development

Run in the `fsharp/` directory.

First run:
```
paket install
./build.sh
```

or `./build.sh -t Watch`

List commands
```sh
bin/console list
```

Run tests locally
```sh
./build.sh -t Tests
```

## Haskell

    Usage: console <day> <input> [<expectedResult>] [-s|--second-puzzle]

First task of the day
```shell
haskell/bin/console 0 data/day0/input.txt
```

Second task of the day
```shell
haskell/bin/console 0 data/day0/input.txt -s
```

NOTE: this will only output the result, if you want to validate directly pass a third argument.

`bin/console` builds the application when needed and then runs it.

### Development

Run in the `haskell/` directory.

Build
```sh
cabal build
```

Open a REPL with the project loaded
```sh
cabal repl
```

Adding a day:
1. create `src/Days/DayNN.hs` exporting `task1` and `task2`
2. list the module under `exposed-modules` in `advent-of-code.cabal`
3. add it to `solve` in `app/Main.hs`

### Cheatsheet (F# → Haskell)

#### Pipes and composition

| F#        | Haskell   | Notes                                           |
| --------- | --------- | ----------------------------------------------- |
| `x \|> f` | `x & f`   | needs `import Data.Function ((&))`              |
| `f >> g`  | `f >>> g` | needs `import Control.Arrow ((>>>))`            |
| `g << f`  | `g . f`   | built in; the usual way to compose              |
| `f <\| x` | `f $ x`   | built in; the usual way to drop parentheses     |

`>>` exists in Haskell, but it sequences two monadic actions and discards the first result — it is not F#'s composition.

The same expression, `sum (filter even (map (* 2) numbers))`, written three ways:

```haskell
-- F# style, left to right
numbers & map (* 2) & filter even & sum

-- idiomatic: $ replaces "parentheses to the end of the line"
sum $ filter even $ map (* 2) numbers

-- idiomatic point-free: compose, no argument named (like F# `let f = List.map .. >> List.sum`)
total = sum . filter even . map (* 2)
```

- List functions take the list as the last argument, like `List.map f xs`, so pipelines work the same way.
- Haskell infers types in any order, so it does not need the data-first pipe; that is why right-to-left `$` and `.` are the norm.

#### Sorting

| F#                        | Haskell              | Import                         |
| ------------------------- | -------------------- | ------------------------------ |
| `List.sort`               | `sort`               | `Data.List`                    |
| `List.sortBy f`           | `sortOn f`           | `Data.List`                    |
| `List.sortByDescending f` | `sortOn (Down . f)`  | `Data.List`, `Data.Ord (Down)` |
| `List.sortWith compare`   | `sortBy compare`     | `Data.List`                    |

Haskell's `sortBy` takes a comparison function (`a -> a -> Ordering`), like F#'s `List.sortWith`. The key-projection version is `sortOn`. `Down` is a wrapper type whose ordering is reversed.

```haskell
sortOn length ["ccc", "a", "bb"]            -- ["a","bb","ccc"]
sortOn (Down . length) ["ccc", "a", "bb"]   -- ["ccc","bb","a"]
```

#### Grouping

`group` and `groupBy` only merge *adjacent* equal elements, and `groupBy` takes an equality test, not a key function:

```haskell
group "aabba"   -- ["aa","bb","a"]   the two runs of 'a' stay separate
```

Two ways to get F#'s `List.groupBy f`:

```haskell
-- 1. sort first, then group; `on` (Data.Function) builds the equality test from a key function
groupBy ((==) `on` length) (sortOn length ["a", "bb", "c", "dd"])
-- [["a","c"],["bb","dd"]]   only the groups, no (key, group) pairs

-- 2. build a Map (import Data.Map qualified as Map); keeps the keys, like F#
Map.fromListWith (++) [(length w, [w]) | w <- ["a", "bb", "c", "dd"]]
-- fromList [(1,["c","a"]),(2,["dd","bb"])]
```

`fromListWith` takes the function that combines values landing on the same key. For counts per key (like `List.countBy`), combine with `(+)` and use `1` as the value.
