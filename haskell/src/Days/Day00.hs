module Days.Day00 (task1, task2) where

import Data.Maybe (mapMaybe)
import Data.Function ((&))
import Control.Arrow((>>>))
import Utils (tryParseInt)

task1 :: [String] -> Int
--task1 input = sum (mapMaybe tryParseInt input)
task1 input = input & mapMaybe tryParseInt & sum

task2 :: [String] -> Int
--task2 input = sum (filter even (mapMaybe tryParseInt input))
task2 input = input & (mapMaybe tryParseInt >>> filter even >>> sum)
