Module Program
    Sub Main()

        Console.WriteLine("Enter a two numbers:")

        Dim a As Integer = Integer.Parse(Console.ReadLine())
        Dim b As Integer = Integer.Parse(Console.ReadLine())

        dim mul as Integer = a * b

        Console.WriteLine("Sum is: "& mul)

    End Sub
End Module