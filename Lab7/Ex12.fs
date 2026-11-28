
module Ex12


let numbers1 = [1; 2; 3; 4; 5]
let numbers2 = [2; 4; 6; 8]

let squares1 = List.map (fun x -> x * x) numbers1
let squares2 = List.map (fun x -> x * x) numbers2

printfn "List.map:"
printfn "Squares of %A = %A" numbers1 squares1
printfn "Squares of %A = %A" numbers2 squares2



let even1 = List.filter (fun x -> x % 2 = 0) numbers1
let even2 = List.filter (fun x -> x % 2 = 0) [10; 15; 20; 25; 30]

printfn "\nList.filter:"
printfn "Even numbers = %A" even1
printfn "Even numbers = %A" even2



let sum1 = List.fold (fun acc x -> acc + x) 0 numbers1
let sum2 = List.fold (fun acc x -> acc + x) 0 [10; 20; 30; 40]

printfn "\nList.fold:"
printfn "Sum of %A = %d" numbers1 sum1
printfn "Sum of [10; 20; 30; 40] = %d" sum2
