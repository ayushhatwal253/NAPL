
#r "nuget: Microsoft.Data.Sqlite, 8.0.11"

open Microsoft.Data.Sqlite

let connection =
    new SqliteConnection("Data Source=students.db")

connection.Open()


let createTable = connection.CreateCommand()
createTable.CommandText <-
    "CREATE TABLE IF NOT EXISTS Students
     (Id INTEGER PRIMARY KEY, Name TEXT, Age INTEGER)"
createTable.ExecuteNonQuery() |> ignore


let clear = connection.CreateCommand()
clear.CommandText <- "DELETE FROM Students"
clear.ExecuteNonQuery() |> ignore


let displayStudents () =
    let cmd = connection.CreateCommand()
    cmd.CommandText <- "SELECT * FROM Students"

    use reader = cmd.ExecuteReader()

    printfn "\nStudent Records:"

    while reader.Read() do
        printfn "ID: %d, Name: %s, Age: %d"
            (reader.GetInt32(0))
            (reader.GetString(1))
            (reader.GetInt32(2))

let insert = connection.CreateCommand()
insert.CommandText <-
    "INSERT INTO Students VALUES (1, 'Rahul', 21)"
insert.ExecuteNonQuery() |> ignore

printfn "After CREATE:"
displayStudents()

printfn "\nAfter READ:"
displayStudents()


let update = connection.CreateCommand()
update.CommandText <-
    "UPDATE Students SET Age = 22 WHERE Id = 1"
update.ExecuteNonQuery() |> ignore

printfn "\nAfter UPDATE:"
displayStudents()


let delete = connection.CreateCommand()
delete.CommandText <-
    "DELETE FROM Students WHERE Id = 1"
delete.ExecuteNonQuery() |> ignore

printfn "\nAfter DELETE:"
displayStudents()

connection.Close()
