Module Program
    Sub Main()
        dim digit as integer = integer.parse(console.readline())

        for i as integer = 1 to 10
            console.writeLine(i * digit)
        next
    End Sub
End Module