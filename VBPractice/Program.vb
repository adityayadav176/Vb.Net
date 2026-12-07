    Public class Product
        dim name as string
        dim price as integer
        
        public Sub new(n as string)
        name = n
        end sub
        public Sub new(n as string, p as integer)
        price = p
        name = n
        end sub

        public Sub DisplayDetails() 
        console.Writeline("name: "& name)
        console.Writeline("Price: "& price)
        end Sub
    end class

Module Program
    Sub Main()

        dim p1 as new Product("Laptop")
        p1.DisplayDetails()
        dim p2 as new Product("Mobile", 25000)
        p2.DisplayDetails()

    End Sub
End Module