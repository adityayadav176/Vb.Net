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

public class Student
    private _marks as integer
    public Property Marks as integer
    Get 
        return _marks
    end Get
    set(value as integer)
        if value >= 0 and value <= 100
        _marks = value
    end if
    end set
    end Property
    public sub DisplayMarks()
    console.WriteLine("Marks: "&Marks)
    end sub
end class

Module Program
    Sub Main()
        dim b1 as new BankAccount(5000) 
            b1.Deposit(2000)
        b1.DisplayBalance()
        dim s1 as new Student()
        s1.Marks = 85
        s1.DisplayMarks()
    End Sub
End Module