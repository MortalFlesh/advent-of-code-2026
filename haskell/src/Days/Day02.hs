module Days.Day02 (task1, task2) where

import Data.List (elemIndex, find)
import Data.Map (Map)
import Data.Map qualified as Map
import Data.Maybe (mapMaybe)

-- | Position of a waypoint on the ring: red, orange, yellow, green, blue, violet.
type Waypoint = Int

waypoints :: String
waypoints = "roygbv"

start :: Waypoint
start = 0

-- | The stops from the first input line; characters that are not a waypoint are skipped.
parseStops :: [String] -> [Waypoint]
parseStops input = mapMaybe (`elemIndex` waypoints) (concat (take 1 input))

-- | Steps forward around the ring; going to the waypoint you are on is a full lap.
distance :: Waypoint -> Waypoint -> Int
distance current target
  | steps == 0 = length waypoints
  | otherwise = steps
  where
    steps = (target - current) `mod` length waypoints

task1 :: [String] -> Int
task1 input = sum (zipWith distance (start : stops) stops)
  where
    stops = parseStops input

-- | All waypoints ordered from the furthest one (a full lap) to the nearest.
furthestFrom :: Waypoint -> [Waypoint]
furthestFrom current = [(current - back) `mod` length waypoints | back <- [0 .. length waypoints - 1]]

task2 :: [String] -> Int
task2 input = travel 0 start remainingStops
  where
    remainingStops = Map.fromListWith (+) [(stop, 1) | stop <- parseStops input]

    travel :: Int -> Waypoint -> Map Waypoint Int -> Int
    travel total current remaining =
      case find (`Map.member` remaining) (furthestFrom current) of
        Nothing -> total
        Just next -> travel (total + distance current next) next (Map.update useOne next remaining)

    useOne :: Int -> Maybe Int
    useOne count = if count > 1 then Just (count - 1) else Nothing

-- | It is not a line-by-line port; it computes the same thing in a more Haskell-shaped way:
-- |
-- | - Parsing: parseStops turns each letter into its position on the ring (r → 0 … v → 5) right away, so the rest works with numbers and there is no waypointsMap lookup. elemIndex is List.tryFindIndex ((=) x).
-- | - distance: the same as your directDistance, written with mod and guards (the | lines are an if / elif chain).
-- | - task1: zipWith distance (start : stops) stops pairs every stop with the one before it, like List.pairwise, and applies distance to each pair. That replaces your recursive travel.
-- | - task2: your Furthest pattern picks the furthest waypoint still present and removes one occurrence. Since only the letter matters, not its position in the list, I keep the remaining stops as counts per waypoint in a Map. furthestFrom generates the order your furthestWaypoints table spells out by hand.
-- | - travel: a recursive function with an accumulator, like yours. It ends when no waypoint is left in the map.
-- |
-- | Three behaviours differ from the F# version:
-- | - No debug or "Instructions:" output; the functions are pure.
-- | - An empty input gives 0 instead of throwing.
-- | - Unknown letters are skipped instead of failing on the map lookup.
