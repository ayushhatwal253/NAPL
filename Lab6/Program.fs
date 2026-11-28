
open System
open System.Text.RegularExpressions

// (1) Reverse string and check palindrome
let reverseString (s: string) =
    new string(Array.rev (s.ToCharArray()))

let isPalindrome (s: string) =
    s = reverseString s

// (2) Transform string
let transformString (s: string) =
    if s |> Seq.forall Char.IsLetter then
        s.ToUpper()
    elif s |> Seq.forall Char.IsDigit then
        s + s
    else
        s

// (3) Validate email using Regex
let isValidEmail (email: string) =
    Regex.IsMatch(email, @"^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$")

[<EntryPoint>]
let main argv =

    // Task 1
    printfn "STRING REVERSE AND PALINDROME"
    let s1 = "madam"
    printfn "String: %s" s1
    printfn "Reverse: %s" (reverseString s1)
    printfn "Palindrome: %b" (isPalindrome s1)

    // Task 2
    printfn "\nSTRING TRANSFORMATION"
    let inputs = ["hello"; "123"; "Hello123"]

    inputs |> List.iter (fun s ->
        printfn "%s -> %s" s (transformString s)
    )

    // Task 3
    printfn "\nEMAIL VALIDATION"
    let emails = ["abc@gmail.com"; "invalidemail"; "user@yahoo.in"]

    emails |> List.iter (fun email ->
        printfn "%s -> %b" email (isValidEmail email)
    )

    0
