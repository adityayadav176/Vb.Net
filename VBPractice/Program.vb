        Public class calc
            Function Add(a as integer, b as integer) as integer
                return a + b
            end Function
            Function Subtract(a as integer, b as integer) as integer
                return a - b
            end Function
            Function Multiply(a as integer, b as integer) as integer
                return a * b
            end Function
        end class
        Module Program
            Sub Main()
            dim c1 as new calc()
            console.WriteLine(c1.Add(20, 10))
            console.WriteLine(c1.Subtract(20, 10))
            console.WriteLine(c1.Multiply(20, 10))
            End Sub
        End Module