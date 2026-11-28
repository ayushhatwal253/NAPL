
module Ex14


[<AbstractClass>]
type Shape() =
    abstract member Area : unit -> float

type Circle(radius: float) =
    inherit Shape()

    override this.Area() =
        3.14 * radius * radius


type Rectangle(length: float, breadth: float) =
    inherit Shape()

    override this.Area() =
        length * breadth


let circle = Circle(5.0)
let rectangle = Rectangle(10.0, 5.0)


printfn "Circle Area: %.2f" (circle.Area())
printfn "Rectangle Area: %.2f" (rectangle.Area())


let shapes: Shape list =
    [ circle :> Shape
      rectangle :> Shape ]

printfn "\nPolymorphism:"

for shape in shapes do
    printfn "Area = %.2f" (shape.Area())
