module Day01

open NUnit.Framework
open System

module TaskA =

    let calculateItemCount list toFind =
        let rec loop remaining acc =
            match remaining with 
            | [] -> acc
            | head::tail ->
                if head = toFind then loop tail (acc + 1)
                else loop tail acc

        loop list 0

    let calculateItemCount' list toFind =
        List.filter(fun x -> x = toFind) list |> List.length

    /// Number can exist only once
    let createHashSet list =
        List.


    [<Test>]
    let Solution () =
        let input = Utils.GetInputAsList "01"
        let intInput = Utils.ListStrToInt input

        let hashSet = createHashSet intInput



        Assert.That(List.length input, Is.GreaterThan(0))


[<Test>]
let B () =
    None
