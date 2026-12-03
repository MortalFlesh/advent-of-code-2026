module Days.Day03 (task1, task2) where

import Data.Set (Set)
import Data.Set qualified as Set

-- | Position of a tree (x, y).
type Position = (Int, Int)

-- | The step from one corner of a square to the next one (x, y).
type Side = (Int, Int)

parseTrees :: [String] -> Set Position
parseTrees input =
  Set.fromList [(x, y) | (y, line) <- zip [0 ..] input, (x, '#') <- zip [0 ..] line]

-- | Whether the trees a and b are two corners of a square whose other corners are trees too.
--
-- > a - b
-- > |   |
-- > c - d
isSquare :: Set Position -> Position -> Position -> Bool
isSquare trees (aX, aY) (bX, bY) = Set.member c trees && Set.member d trees
  where
    (sideX, sideY) = (bX - aX, bY - aY)
    c = (aX - sideY, aY + sideX)
    d = (bX - sideY, bY + sideX)

-- | Counts squares over all pairs of trees a and b whose side a -> b is allowed.
countSquares :: (Side -> Bool) -> Set Position -> Int
countSquares isAllowedSide trees =
  length
    [ ()
      | a@(aX, aY) <- positions,
        b@(bX, bY) <- positions,
        isAllowedSide (bX - aX, bY - aY),
        isSquare trees a b
    ]
  where
    positions = Set.toList trees

-- | Only squares aligned with the grid: b is to the right of a on the same line.
task1 :: [String] -> Int
task1 input = countSquares isInLine (parseTrees input)
  where
    isInLine (sideX, sideY) = sideX > 0 && sideY == 0

-- | Rotated squares too: b is anywhere to the right of a, on the same line or below.
task2 :: [String] -> Int
task2 input = countSquares isInLineOrBelow (parseTrees input)
  where
    isInLineOrBelow (sideX, sideY) = sideX > 0 && sideY >= 0
