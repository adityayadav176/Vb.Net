Module Program
    Sub Main()
        dim number as integer = 0
        if number > 0 then 
            if number mod 2 =  0 then
                console.writeline("Number is positive and even")
            else 
                console.writeline("Number is positive and odd")
            end if
        else
            console.writeline("number is negative or zero")
    end if
    End Sub
End Module