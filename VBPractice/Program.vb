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

    public class Person 
        public name as string
    end class

    public class Student
        Inherits Person
        public RollNo as integer
    end class

    public class Result
        Inherits Student
        public Marks as integer

        public sub new(n as string, r as integer, m as integer)
        name = n
        RollNo = r
        Marks = m
        end sub

        public sub DisplayResult()
            console.WriteLine("name: "& name)
            console.WriteLine("RollNo: "& RollNo)
            console.WriteLine("marks: "& Marks)
        end sub
    end class

    public class Animal
        public Overridable sub Sound()
            console.WriteLine("Animal makes a sound")
        end sub
    end class

    public class Dog
        Inherits Animal
        public overrides sub Sound()
            console.WriteLine("Dog barks")
        end sub
    end class

    public class Calculator
        function Add(a as integer, b as integer) 
            return a + b
        end function
        function Add(a as integer, b as integer, c as integer) 
            return a + b + c
        end function
        function Add(a as Double, b as Double) 
            return a + b
        end function
    end class

Public MustInherit Class Shape
    Public MustOverride Function Area() As Integer
End Class

Public Class Rectangle
    Inherits Shape

    Public Overrides Function Area() As Integer
        Dim l As Integer = 10
        Dim w As Integer = 5
        Return l * w
    End Function
End Class

function fact(n as integer) as integer
    if n <= 1 
        return 1
    end if
    return n * fact(n-1)
end function

Function isPalindrome() as boolean
    Dim n As Integer = Integer.Parse(Console.ReadLine())
    Dim original As Integer = n
    Dim reverse As Integer = 0
    Dim digit As Integer

    while n > 0
        digit = n mod 10
        reverse = reverse * 10 + digit
        n = n / 10
    end while

    if original = reverse then 
        console.WriteLine("Palindrone")
    else 
        console.WriteLine("Not Palindron")
    end if
end Function

Module Program
    Sub Main()

        Dim n As Integer = Integer.Parse(Console.ReadLine())
        Dim original As Integer = n
        Dim reverse As Integer = 0
        Dim digit As Integer

        While n > 0
            digit = n Mod 10
            reverse = reverse * 10 + digit
            n = n \ 10
        End While

        If original = reverse Then
            Console.WriteLine("Palindrome")
        Else
            Console.WriteLine("Not Palindrome")
        End If

    End Sub
End Module