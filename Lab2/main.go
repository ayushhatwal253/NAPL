package main

import (
	"fmt"

	"example.com/app/mathutil"
)

func main() {
	fmt.Println(mathutil.Add(5, 3))

	var n int
	fmt.Print("enter: ")
	fmt.Scan(&n)

	fmt.Println("Factorial:", factorial(n))

	var base, exponent int
	fmt.Print("enter base : ")
	fmt.Scan(&base)

	fmt.Print("enter exponent : ")
	fmt.Scan(&exponent)

	fmt.Println("Power: ", power(base, exponent))
}
