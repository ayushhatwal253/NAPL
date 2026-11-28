package main

import "fmt"

func main() {

	students := []string{"Kavya", "Anushka", "Sneha"}
	fmt.Println("Initial Slice:", students)

	students = append(students, "Priya")
	fmt.Println("After Adding:", students)

	index := 1
	students = append(students[:index], students[index+1:]...)
	fmt.Println("After Removing Index 1:", students)

	students[1] = "Rahul"
	fmt.Println("After Updating Index 1:", students)

	marks := map[string]int{
		"Math":    87,
		"English": 76,
	}
	fmt.Println("\nInitial Map:", marks)

	marks["Science"] = 92
	fmt.Println("After Inserting Science:", marks)

	delete(marks, "English")
	fmt.Println("After Deleting English:", marks)

	if mark, found := marks["Math"]; found {
		fmt.Println("Marks in Math:", mark)
	}

	fmt.Println("Final Map:", marks)
}
