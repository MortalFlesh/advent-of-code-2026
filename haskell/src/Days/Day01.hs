module Days.Day01 (task1, task2) where

import Data.Maybe (mapMaybe)
import Data.Function ((&))
import Data.List
import Data.Map qualified as Map
import Data.Ord
import Utils (tryParseInt)

task1 :: [String] -> Int
task1 input =
  input
  & mapMaybe tryParseInt
  & map (\number -> (number, 1 :: Int))
  & Map.fromListWith (+)
  & Map.toList
  & sortOn (Down . snd)
  & map fst
  & topThree
  & product
  where
    topThree (one : two : three : _) = [one, two, three]
    topThree _ = []

task2 :: [String] -> Int
task2 input =
  input
  & mapMaybe tryParseInt
  & map (\number -> (number, 1 :: Int))
  & Map.fromListWith (+)
  & Map.toList
  & sortOn snd
  & map fst
  & topThree
  & product
  where
    topThree (one : two : three : _) = [one, two, three]
    topThree _ = []
