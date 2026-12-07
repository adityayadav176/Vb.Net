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
        _balance += amount
    end sub

    public sub new(amount as integer)
        _balance = amount
    end sub

    public sub DisplayBalance()
    console.WriteLine(Balance)
    end sub

    end class

Module Program
    Sub Main()
        dim b1 as new BankAccount(5000) 
            b1.Deposit(2000)
        b1.DisplayBalance()
    End Sub
End Module