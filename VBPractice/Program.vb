Module Program
    Sub Main()
        console.Writeline("Enter a day number")
        dim day as integer = integer.parse(console.readline())
        select case day
        case 1
            console.Writeline("Monday")
        case 2
            console.Writeline("tuesday")
        case 3
            console.Writeline("wednesday")
        case 4
            console.Writeline("thursday")
        case 5
            console.Writeline("friday")
        case 6
            console.Writeline("saturday")
        case 7
            console.Writeline("sunday")
        case else
            console.Writeline("Invalid day")
        end select
    End Sub
End Module