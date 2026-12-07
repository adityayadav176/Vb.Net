        Public class Car
        Public brand as string
        Public model as string
        public price as integer
        sub DisplayDetails() 
            console.writeLine("Brand: " & brand)
            console.writeLine("Model: " & model)
            console.writeLine("Price: " & price)
        end sub    
        end class
        Module Program
            Sub Main()
            dim c1 as new Car()
                c1.brand = "Toyota"
                c1.model = "Fortuner"
                c1.price = 4000000
            dim c2 as new Car()
                c2.brand = "Tata"
                c2.model = "Nexon"
                c2.price = 1200000
            c1.DisplayDetails()
            c2.DisplayDetails()
            End Sub
        End Module