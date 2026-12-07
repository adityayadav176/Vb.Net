Public Class Student

    Public name As String
    Public age As Integer

    Public Sub New(n As String, a As Integer)
        name = n
        age = a
    End Sub

    Public Sub DisplayDetails()
        Console.WriteLine("Name: " & name)
        Console.WriteLine("Age: " & age)
    End Sub

End Class

Module Program
    Sub Main()

        Dim s1 As New Student("Aditya", 20)

        s1.DisplayDetails()

    End Sub
End Module