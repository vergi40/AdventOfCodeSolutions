module Utils

open System
open System.IO

let GetFilePath dayName =
    // TODO local folder search
    let folder = @"C:\Git\AdventOfCodeSolutions\Input\2026"
    Path.Combine(folder, dayName + ".txt")

/// Returns input as Array. dayName as "01" or "22"
let GetInput dayName = 
    let filePath = GetFilePath dayName
    File.ReadAllLines(filePath)

/// Returns input as List. dayName as "01" or "22"
let GetInputAsList dayName = 
    let filePath = GetFilePath dayName
    File.ReadAllLines(filePath) |> Array.toList

/// Convert List contents from string to int. Only if sure the contents are integers as strings
let ListStrToInt strList = 
    List.map (fun x -> Int32.Parse x)