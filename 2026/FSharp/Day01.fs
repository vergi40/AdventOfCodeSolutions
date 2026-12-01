module Day01

open NUnit.Framework
open System

[<Test>]
let A () =
    let input = Utils.GetInputAsList "01"
    let intInput = Utils.ListStrToInt input


    Assert.That(List.length input, Is.GreaterThan(0))


[<Test>]
let B () =
    None
