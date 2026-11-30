module Utils
  ( readLines,
    readContent,
    trim,
    tryParseInt,
    tryParseInteger,
  )
where

import Data.Char (isSpace)
import Data.List (dropWhileEnd)
import Text.Read (readMaybe)

readLines :: FilePath -> IO [String]
readLines filePath = lines <$> readFile filePath

readContent :: FilePath -> IO String
readContent = readFile

trim :: String -> String
trim = dropWhileEnd isSpace . dropWhile isSpace

tryParseInt :: String -> Maybe Int
tryParseInt = readMaybe

tryParseInteger :: String -> Maybe Integer
tryParseInteger = readMaybe
