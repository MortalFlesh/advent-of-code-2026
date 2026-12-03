module Main (main) where

import Data.List (partition)
import System.Directory (doesFileExist)
import System.Environment (getArgs)
import System.Exit (exitFailure)
import System.IO (hPutStrLn, stderr)
import Text.Read (readMaybe)
import Utils (readContent, readLines, trim)
import Days.Day00 qualified as Day00
import Days.Day01 qualified as Day01
import Days.Day02 qualified as Day02
import Days.Day03 qualified as Day03

data Puzzle = First | Second

data Args = Args
  { argDay :: Int,
    argInput :: FilePath,
    argExpected :: Maybe String,
    argPuzzle :: Puzzle
  }

-- todo - add more days here ...
solve :: Int -> Puzzle -> Maybe ([String] -> String)
solve 0 First = Just (show . Day00.task1)
solve 0 Second = Just (show . Day00.task2)
solve 1 First = Just (show . Day01.task1)
solve 1 Second = Just (show . Day01.task2)
solve 2 First = Just (show . Day02.task1)
solve 2 Second = Just (show . Day02.task2)
solve 3 First = Just (show . Day03.task1)
solve 3 Second = Just (show . Day03.task2)
solve _ _ = Nothing

usage :: String
usage = "Usage: console <day> <input> [<expectedResult>] [-s|--second-puzzle]"

parseArgs :: [String] -> Either String Args
parseArgs args =
  case positional of
    [day, input] -> create day input Nothing
    [day, input, expected] -> create day input (Just expected)
    _ -> Left usage
  where
    (flags, positional) = partition (`elem` ["-s", "--second-puzzle"]) args
    puzzle = if null flags then First else Second
    create day input expected =
      case readMaybe day of
        Just dayNumber -> Right (Args dayNumber input expected puzzle)
        Nothing -> Left ("Day " ++ show day ++ " is not a number.")

resolveExpected :: String -> IO String
resolveExpected expected = do
  isFile <- doesFileExist expected
  if isFile
    then trim <$> readContent expected
    else pure expected

failWith :: String -> IO a
failWith message = do
  hPutStrLn stderr message
  exitFailure

run :: Args -> IO ()
run args =
  case solve (argDay args) (argPuzzle args) of
    Nothing -> failWith ("Day " ++ show (argDay args) ++ " is not ready yet.")
    Just task -> do
      inputLines <- readLines (argInput args)
      expected <- traverse resolveExpected (argExpected args)
      let actual = task inputLines
      case expected of
        Nothing -> putStrLn ("Result value is " ++ actual)
        Just value
          | value == actual -> putStrLn "Done"
          | otherwise -> failWith ("Value " ++ actual ++ " is not same as expected " ++ value ++ ".")

main :: IO ()
main = do
  args <- getArgs
  either failWith run (parseArgs args)
