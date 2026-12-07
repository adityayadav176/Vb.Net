    public class BankAccount
    private _balance as integer
    public Property Balance as integer
    Get
        return _balance
    end Get
    set(value as integer) 
        _balance = value
    end set
    end Property

    public sub Deposit(amount as integer) 
        Balance += amount
    end sub

    public sub new(amount as integer)
        Balance = amount
    end sub

    public sub DisplayBalance()
    console.WriteLine(Balance)
    end sub

    end class

' public class Student
'     private _marks as integer
'     public Property Marks as integer
'     Get 
'         return _marks
'     end Get
'     set(value as integer)
'         if value >= 0 and value <= 100
'         _marks = value
'     end if
'     end set
'     end Property
'     public sub DisplayMarks()
'     console.WriteLine("Marks: "&Marks)
'     end sub
' end class















public class Person
    public name as string
    public sub DisplayName()
    console.WriteLine("Name: "&name)
    end sub
end class

    public class Student
    Inherits Person
    public rollNo as integer
    public sub DisplayDetails()
    console.WriteLine("RollNo: "&rollNo)
    end sub
    public sub new(r as integer, n as string)
    rollNo = r
    name = n
    end sub
    end class

Module Program
    Sub Main()
        dim s1 as new Student(101, "Aditya")
        s1.DisplayName()
        s1.DisplayDetails()
    End Sub
End Module