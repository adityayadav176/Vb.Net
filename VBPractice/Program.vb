Imports System.IO

Module Program
    Sub Main()
        Using writer As New StreamWriter("student.txt")
            writer.WriteLine("Name: Aditya")
            writer.WriteLine("Course: BCA")
        End Using

        Console.WriteLine("Data written successfully")
    End Sub
End Module