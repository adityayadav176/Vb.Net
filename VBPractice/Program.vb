    Module Program
        Sub Main()
            dim digits() as integer = {10, 20, 30, 40, 50}
            dim sum as integer = 0
            for i as integer = 0 to digits.length - 1
                sum += digits(i)
                console.WriteLine(digits(i))
            next
            console.WriteLine(sum)
        End Sub
    End Module